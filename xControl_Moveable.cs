
    public class xControl_Moveable
    {

        /* ======================================================== Using
         public bool xMovable { get; set; } = false;
        protected override void OnMouseDown(MouseEventArgs e)
        {

            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && xMovable)
            {
                this.Cursor = Cursors.SizeAll;
                xControl_Moveable.xMoveControl(this);
                this.Cursor = Cursors.Default;
            }
        } 
         */

        /// Moving Form
        const int WM_NCLBUTTONDOWN = 0xA1;
        const int HT_CAPTION = 0x2;
        [DllImportAttribute("user32.dll")]
        static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        static extern bool ReleaseCapture();
        public static void xMoveControl(Control ctl)
        {
            ReleaseCapture();
            ctl.Cursor = Cursors.SizeAll;
            SendMessage(ctl.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            ctl.Cursor = Cursors.Default;
        }

        public static void xResizeControl(Control ctl, MouseEventArgs e)
        {
            int msg = -1; //if (msg == -1) at the end of this, then the mousedown is not a drag.

            if (e.Y < 8)
            {
                msg = 12; //Top
                if (e.X < 25) msg = 13; //Top Left
                if (e.X > ctl.Width - 25) msg = 14; //Top Right
            }
            else if (e.X < 8)
            {
                msg = 10; //Left
                if (e.Y < 17) msg = 13;
                if (e.Y > ctl.Height - 17) msg = 16;
            }
            else if (e.Y > ctl.Height - 9)
            {
                msg = 15; //Bottom
                if (e.X < 25) msg = 16;
                if (e.X > ctl.Width - 25) msg = 17;
            }
            else if (e.X > ctl.Width - 9)
            {
                msg = 11; //Right
                if (e.Y < 17) msg = 14;
                if (e.Y > ctl.Height - 17) msg = 17;
            }

            if (msg != -1)
            {
                ReleaseCapture(); //Release current mouse capture
                ctl.Cursor = Cursors.SizeAll;
                SendMessage(ctl.Handle, 0xA1, msg, 0);
                //Tell the OS that you want to drag the window.
                ctl.Cursor = Cursors.Default;
            }
        }

        public Control xControl { get; set; }
        public xControl_Moveable(Control pctl)
        {
            xControl = pctl;
            xControl.MouseDown += XControl_MouseDown;
        }

        public bool xAllowMoveAndResize { get; set; } = false;
        private void XControl_MouseDown(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                if (!xAllowMoveAndResize) return;
                int xx = e.X;
                int yy = e.Y;
                bool move = false;
                if (xx > 10 && yy > 10 && xx < xControl.Width - 10 && yy < xControl.Height - 10) move = true;
                if (move)
                {
                    xMoveControl(xControl);

                }
                else
                {
                    xResizeControl(xControl, e);
                }
            }
        }
        #region "Set Top Most of Form"
        /// <summary>
        /// Make Form Stay Always on Top of Every Window
        //const and dll functions for moving form : using System.Runtime.InteropServices;
        /// 
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        static readonly IntPtr HWND_TOP = new IntPtr(0);
        static readonly IntPtr HWND_BOTTOM = new IntPtr(1);
        const UInt32 SWP_NOSIZE = 0x0001;
        const UInt32 SWP_NOMOVE = 0x0002;
        const UInt32 TOPMOST_FLAGS = SWP_NOMOVE | SWP_NOSIZE;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        public static void DoTopMost(Control ctl, bool pflag)
        {
            if (pflag)
                SetWindowPos(ctl.Handle, HWND_TOPMOST, 0, 0, 0, 0, TOPMOST_FLAGS);
            else
                SetWindowPos(ctl.Handle, HWND_NOTOPMOST, 0, 0, 0, 0, TOPMOST_FLAGS);

        }

        #endregion

    }

