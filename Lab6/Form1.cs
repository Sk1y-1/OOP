using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Lab6
{
    public partial class Form1 : Form
    {
        
        private readonly Dictionary<string, Process?> objectProcesses = new();
        private readonly string[] objectNames = ["Object2", "Object3"];
        private const int WM_COPYDATA = 0x004A;
        private const int WM_OBJECT2_READY = 0x8001;
        private const int WM_DRAW = 0x8002;
        private const int SW_RESTORE = 9;

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        [DllImport("user32.dll")]

        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref COPYDATASTRUCT lParam);
        [DllImport("user32.dll")]

        private static extern bool MoveWindow(IntPtr hWnd, int x, int y, int width, int height, bool repaint);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int cmd);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private static void SendText(Process target, string text, IntPtr from)
        {
            while (target.MainWindowHandle == IntPtr.Zero)
            {
                Thread.Sleep(50);
                target.Refresh();
            }

            target.WaitForInputIdle();
            target.Refresh();

            COPYDATASTRUCT data = new()
            {
                cbData = text.Length * 2,
                lpData = Marshal.StringToHGlobalUni(text)
            };
            SendMessage(target.MainWindowHandle, WM_COPYDATA, from, ref data);
            Marshal.FreeHGlobal(data.lpData);
        }

        public Form1()
        {
            InitializeComponent();
            this.Text = "Lab6";

            foreach (string objectName in objectNames)
            {
                objectProcesses[objectName] = null;
            }
        }

        private void виконатиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using InputDialog dialog = new();
            if (dialog.ShowDialog() != DialogResult.OK) return;
            if (dialog.N < 1 || dialog.Min >= dialog.Max)
            {
                MessageBox.Show("Invalid input values. Please ensure that N is greater than 0 and Min is less than Max.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (string objectName in objectNames)
            {
                string path = GetObjectExePath(objectName);
                objectProcesses[objectName] = StartIfNeeded(objectProcesses[objectName], path, objectName);
            }
            string message = $"{dialog.N} {dialog.Min} {dialog.Max}";
            SendText(objectProcesses["Object2"]!, message, this.Handle);
        }
        private string GetObjectExePath(string objectName)
        {
            return Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                $@"..\..\..\..\{objectName}\bin\Debug\net10.0-windows\{objectName}.exe"));

        }
        private static Process? StartIfNeeded(Process? p, string path, string objectName)
        {
            if (p != null && !p.HasExited)
                return p;

            Process[] exist = Process.GetProcessesByName(objectName);
            if (exist.Length > 0)
            {
                for (int i = 1; i < exist.Length; i++)
                {
                    exist[i].Dispose();
                }
                return exist[0];
            }

            return Process.Start(path);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            foreach (string key in objectProcesses.Keys.ToList())
            {
                Process? p = objectProcesses[key];
                if (p != null && !p.HasExited)
                {
                    p.Kill();
                    p.Dispose();
                }
            }
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_OBJECT2_READY)
            {
                ArrangeWindows();
                IntPtr target = WaitForWindow("Object3");
                
                if (target != IntPtr.Zero)
                PostMessage(target, WM_DRAW, IntPtr.Zero, IntPtr.Zero);
            }
            base.WndProc(ref m);
        }

        private IntPtr WaitForWindow(string name)
        {
            Process? p = objectProcesses[name];
            if (p == null) return IntPtr.Zero;

            for (int i = 0; i < 100 && !p.HasExited; i++)   
            {
                p.Refresh();
                if (p.MainWindowHandle != IntPtr.Zero)
                    return p.MainWindowHandle;
                Thread.Sleep(50);
            }
            return IntPtr.Zero;
        }
        private void ArrangeWindows()
        {
            Rectangle area = Screen.FromControl(this).WorkingArea; 
            int half = area.Width / 2;
            int topHeight = area.Height * 3 / 4;

            IntPtr w2 = WaitForWindow("Object2");
            IntPtr w3 = WaitForWindow("Object3");

            if (w2 != IntPtr.Zero)
            {
                ShowWindow(w2, SW_RESTORE);
                MoveWindow(w2, area.Left, area.Top, half, topHeight, true);
            }
            if (w3 != IntPtr.Zero)
            {
                ShowWindow(w3, SW_RESTORE);
                MoveWindow(w3, area.Left + half, area.Top, half, topHeight, true);
            }

            WindowState = FormWindowState.Normal;
            Bounds = new Rectangle(area.Left, area.Top + topHeight, area.Width, area.Height - topHeight);
        }
    }
}


