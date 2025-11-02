namespace VesSEA_Client
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            blazorWebView = new Microsoft.AspNetCore.Components.WebView.WindowsForms.BlazorWebView();
            CloseButton = new Label();
            MaximizeButton = new Label();
            MinimizeButton = new Label();
            SuspendLayout();
            // 
            // blazorWebView
            // 
            blazorWebView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            blazorWebView.Location = new Point(2, 25);
            blazorWebView.Name = "blazorWebView";
            blazorWebView.Size = new Size(686, 741);
            blazorWebView.StartPath = "/";
            blazorWebView.TabIndex = 0;
            blazorWebView.Text = "blazorWebView1";
            // 
            // CloseButton
            // 
            CloseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseButton.BackColor = Color.FromArgb(64, 64, 64);
            CloseButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            CloseButton.ForeColor = SystemColors.ButtonHighlight;
            CloseButton.Location = new Point(665, 0);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(25, 25);
            CloseButton.TabIndex = 4;
            CloseButton.Text = "✕";
            CloseButton.TextAlign = ContentAlignment.MiddleCenter;
            CloseButton.Click += CloseButton_Click;
            CloseButton.MouseEnter += CloseButton_MouseEnter;
            // 
            // MaximizeButton
            // 
            MaximizeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            MaximizeButton.BackColor = Color.FromArgb(64, 64, 64);
            MaximizeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            MaximizeButton.ForeColor = SystemColors.ButtonHighlight;
            MaximizeButton.Location = new Point(640, 0);
            MaximizeButton.Name = "MaximizeButton";
            MaximizeButton.Size = new Size(25, 25);
            MaximizeButton.TabIndex = 5;
            MaximizeButton.Text = "▢";
            MaximizeButton.TextAlign = ContentAlignment.MiddleCenter;
            MaximizeButton.Click += MaximizeButton_Click;
            // 
            // MinimizeButton
            // 
            MinimizeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            MinimizeButton.BackColor = Color.FromArgb(64, 64, 64);
            MinimizeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            MinimizeButton.ForeColor = SystemColors.ButtonHighlight;
            MinimizeButton.Location = new Point(615, 0);
            MinimizeButton.Name = "MinimizeButton";
            MinimizeButton.Size = new Size(25, 25);
            MinimizeButton.TabIndex = 6;
            MinimizeButton.Text = "━";
            MinimizeButton.TextAlign = ContentAlignment.MiddleCenter;
            MinimizeButton.Click += MinimizeButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(690, 768);
            Controls.Add(MinimizeButton);
            Controls.Add(MaximizeButton);
            Controls.Add(CloseButton);
            Controls.Add(blazorWebView);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(690, 768);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VesSEA";
            MouseDown += MainForm_MouseDown;
            MouseLeave += MainForm_MouseLeave;
            MouseMove += MainForm_MouseMove;
            MouseUp += MainForm_MouseUp;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.AspNetCore.Components.WebView.WindowsForms.BlazorWebView blazorWebView;
        private Label CloseButton;
        private Label MaximizeButton;
        private Label MinimizeButton;
    }
}
