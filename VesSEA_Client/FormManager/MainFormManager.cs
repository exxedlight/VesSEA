using VesSEA_Client.FormManager.Models;

namespace VesSEA_Client.FormManager
{
    public enum ResizeArea
    {
        None,
        Top,
        Bottom,
        Left,
        Right,
        TopLeft,
        BottomLeft,
        BottomRight
    }

    internal class MainFormManager
    {
        public static Color FormBackColor = Color.FromArgb(64,64,64);
        public static Color NavButtonsHoverColor = Color.DimGray;

        private static int NavButtonSize = 25;

        private static readonly Point MinFormSize = new Point(690, 450);

        public static (Cursor, ResizeArea) GetCursorState(Point CursorOnFormLocation, Size FormSize)
        {
            //  nav-buttons check
            if(
                (CursorOnFormLocation.X >= FormSize.Width - NavButtonSize*3 && CursorOnFormLocation.Y <= 2) ||
                (CursorOnFormLocation.X >= FormSize.Width - 2 && CursorOnFormLocation.Y < NavButtonSize)
                )
                return (Cursors.Default, ResizeArea.None);


            //  --  2-side
            if (CursorOnFormLocation.X <= 2 && CursorOnFormLocation.Y <= 2)  //  top-left
                return (Cursors.SizeNWSE, ResizeArea.TopLeft);
            
            else if (CursorOnFormLocation.X <= 2 && CursorOnFormLocation.Y >= FormSize.Height - 2)    //  bottom-left
                return (Cursors.SizeNESW, ResizeArea.BottomLeft);
            
            else if (CursorOnFormLocation.X >= FormSize.Width - 2 && CursorOnFormLocation.Y >= FormSize.Height - 2) //  bottom-right
                return (Cursors.SizeNWSE, ResizeArea.BottomRight);
            

            //  -- 1-side
            else if (CursorOnFormLocation.X <= 2)
                return (Cursors.SizeWE, ResizeArea.Left);
            
            else if(CursorOnFormLocation.X >= FormSize.Width - 2)
                return (Cursors.SizeWE, ResizeArea.Right);
            
            else if (CursorOnFormLocation.Y <= 2)
                return (Cursors.SizeNS, ResizeArea.Top);
            
            else if (CursorOnFormLocation.Y >= FormSize.Height - 2)
                return (Cursors.SizeNS, ResizeArea.Bottom);
            
            else
                return (Cursors.Default, ResizeArea.None);
        }
    
        public static ResizeCalculationOutput GetResizeParameters(ResizeCalculationInputData resizeParams)
        {
            int deltaX = resizeParams.currentCursorLocation.X - resizeParams.prevCursorLocation.X;
            int deltaY = resizeParams.currentCursorLocation.Y - resizeParams.prevCursorLocation.Y;

            Point newLocation = resizeParams.CurrentFormLocation;
            Size newSize = resizeParams.CurrentFormSize;

            switch (resizeParams.resizeArea)
            {
                case ResizeArea.Top:
                    newLocation = new Point(resizeParams.CurrentFormLocation.X, resizeParams.CurrentFormLocation.Y + deltaY);
                    newSize = new Size(resizeParams.CurrentFormSize.Width, resizeParams.CurrentFormSize.Height - deltaY);
                    break;

                case ResizeArea.Bottom:
                    newSize = new Size(resizeParams.CurrentFormSize.Width, resizeParams.CurrentFormSize.Height + deltaY);
                    break;

                case ResizeArea.Left:
                    newLocation = new Point(resizeParams.CurrentFormLocation.X + deltaX, resizeParams.CurrentFormLocation.Y);
                    newSize = new Size(resizeParams.CurrentFormSize.Width - deltaX, resizeParams.CurrentFormSize.Height);
                    break;

                case ResizeArea.Right:
                    newSize = new Size(resizeParams.CurrentFormSize.Width + deltaX, resizeParams.CurrentFormSize.Height);
                    break;

                case ResizeArea.TopLeft:
                    newSize = new Size(resizeParams.CurrentFormSize.Width - deltaX, resizeParams.CurrentFormSize.Height - deltaY);
                    newLocation = new Point(resizeParams.CurrentFormLocation.X + deltaX, resizeParams.CurrentFormLocation.Y + deltaY);
                    break;

                case ResizeArea.BottomLeft:
                    newSize = new Size(resizeParams.CurrentFormSize.Width - deltaX, resizeParams.CurrentFormSize.Height + deltaY);
                    newLocation = new Point(resizeParams.CurrentFormLocation.X + deltaX, resizeParams.CurrentFormLocation.Y);
                    break;

                case ResizeArea.BottomRight:
                    newSize = new Size(resizeParams.CurrentFormSize.Width + deltaX, resizeParams.CurrentFormSize.Height + deltaY);
                    break;

                case ResizeArea.None:
                    break;
            }

            // Min size check
            if (newSize.Width < MinFormSize.X) { newSize.Width = MinFormSize.X; newLocation.X = resizeParams.CurrentFormLocation.X; }
            if (newSize.Height < MinFormSize.Y) { newSize.Height = MinFormSize.Y; newLocation.Y = resizeParams.CurrentFormLocation.Y; }

            //  Location limit
            //if (newLocation.X + newSize.Width - 100 < 0) newLocation.X = resizeParams.CurrentFormLocation.X;
            //if (newLocation.Y < 0) newLocation.Y = 0;
            //if(newLocation.X + 100 > Screen.PrimaryScreen.Bounds.Width) newLocation.X = 

            return new ResizeCalculationOutput
            {
                newCursorLocation = resizeParams.currentCursorLocation,
                newFormLocation = newLocation,
                newFormSize = newSize
            };
        }
    }
}
