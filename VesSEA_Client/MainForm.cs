using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;
using VesSEA_Client.FormManager;
using VesSEA_Client.FormManager.Models;
using VesSEA_Client.Razor;
using VesSEA_Lib;

namespace VesSEA_Client
{
    public partial class MainForm : Form
    {
        private int ScreenWidth;
        private int ScreenHeight;

        public MainForm()
        {
            InitializeComponent();

            var services = new ServiceCollection();
            services.AddWindowsFormsBlazorWebView();
            //services.AddSingleton<LayoutStates>();

            blazorWebView.HostPage = "wwwroot\\index.html";
            blazorWebView.Services = services.BuildServiceProvider();
            blazorWebView.RootComponents.Add<FormLayout>("#app");

            ScreenWidth = Screen.PrimaryScreen!.Bounds.Width;
            ScreenHeight = Screen.PrimaryScreen!.Bounds.Height;

            //  Nav buttons common events
            MinimizeButton.MouseEnter += NavButton_MouseEnter!;
            MinimizeButton.MouseLeave += NavButton_MouseLeave!;

            MaximizeButton.MouseEnter += NavButton_MouseEnter!;
            MaximizeButton.MouseLeave += NavButton_MouseLeave!;

            CloseButton.MouseLeave += NavButton_MouseLeave!;

            ClearTempDir();
        }

        private bool isDragging = false;
        private bool canResize = false;
        private bool isResizing = false;
        private Point dragStartLocation;

        private ResizeArea resizeArea = ResizeArea.None;


        //  --- WINDOW DRAG/RESIZE LOGIC
        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (canResize)
                {
                    isResizing = true;
                    dragStartLocation = this.PointToScreen(e.Location);
                }
                else
                {
                    isDragging = true;
                    dragStartLocation = e.Location;
                }
            }
        }

        private void MainForm_MouseUp(object sender, MouseEventArgs e)
        {
            //  Finish resize
            if (isResizing)
            {
                isResizing = false;
                return;
            }

            //  Cursor on screen position
            Point currentLocation = this.PointToScreen(e.Location);

            //  Right border finish, open window on RIGHT screen`s half
            if (currentLocation.X >= ScreenWidth - 2)
            {
                this.Size = new Size(ScreenWidth / 2, ScreenHeight);
                this.Location = new Point(ScreenWidth / 2, 0);
            }
            //  Left border finish, open window on LEFT screen`s half
            if (currentLocation.X <= 0)
            {
                this.Size = new Size(ScreenWidth / 2, ScreenHeight);
                this.Location = new Point(0, 0);
            }
            //  Top border finish, maximize window, if already not
            if (currentLocation.Y <= 0 && this.WindowState != FormWindowState.Maximized)
            {
                MaximizeButton_Click(null!, null!);
            }

            //  return primary back color and reset flags
            this.BackColor = MainFormManager.FormBackColor;
            isDragging = false;
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            //  RESIZE LOGIC
            if (isResizing)
            {
                ResizeCalculationOutput resizeResponse = MainFormManager.GetResizeParameters(new ResizeCalculationInputData
                {
                    currentCursorLocation = this.PointToScreen(e.Location),
                    CurrentFormLocation = this.Location,
                    CurrentFormSize = this.Size,
                    prevCursorLocation = dragStartLocation,
                    resizeArea = resizeArea
                });
                this.Size = resizeResponse.newFormSize;
                this.Location = resizeResponse.newFormLocation;
                dragStartLocation = resizeResponse.newCursorLocation;
                return;
            }

            //  Points
            Point CursorOnScreenLocation = this.PointToScreen(e.Location);
            Point CursorOnFormLocation = e.Location;

            //  RESIZE STATE CHECK
            var ResizeState = MainFormManager.GetCursorState(CursorOnFormLocation, this.Size);
            this.Cursor = ResizeState.Item1;
            resizeArea = ResizeState.Item2;
            canResize = this.Cursor != Cursors.Default;

            //  DRAG LOGIC
            if (isDragging)
            {
                Point newLocation = this.PointToScreen(e.Location);
                newLocation.Offset(-dragStartLocation.X, -dragStartLocation.Y);
                this.Location = newLocation;

                if (
                    CursorOnScreenLocation.X >= ScreenWidth - 2 ||
                    CursorOnScreenLocation.X <= 0 ||
                    CursorOnScreenLocation.Y <= 0)
                {
                    this.BackColor = Color.DarkOrange;

                }
                else
                {
                    this.BackColor = MainFormManager.FormBackColor;
                }
            }
        }

        //  --- --- ---




        // --- NAVIGATION PANEL

        // Close button
        private void CloseButton_Click(object sender, EventArgs e)
        {
            ClearTempDir();
            Application.Exit();
        }
        private void CloseButton_MouseEnter(object sender, EventArgs e) => CloseButton.BackColor = Color.Red;


        // Common
        private void NavButton_MouseEnter(object sender, EventArgs e) => (sender as Label)!.BackColor = MainFormManager.NavButtonsHoverColor;
        private void NavButton_MouseLeave(object sender, EventArgs e) => (sender as Label)!.BackColor = MainFormManager.FormBackColor;


        private void MinimizeButton_Click(object sender, EventArgs e) => this.WindowState = FormWindowState.Minimized;
        private void MainForm_MouseLeave(object sender, EventArgs e) => this.Cursor = Cursors.Default;


        // Maximize / Minimize button

        private void MaximizeButton_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                MaximizeButton.Text = "▢";
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                MaximizeButton.Text = "❒";
            }
        }
        

        //  --- --- ---

        //  SERVICE
        private void ClearTempDir()
        {
            string tempPath = AppPaths.TempDirectoryPath;

            List<string> tempFiles = Directory.GetFiles(tempPath).ToList();

            foreach (string file in tempFiles)
                File.Delete(file);
        }

    }
}
