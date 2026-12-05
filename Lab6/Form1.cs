using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Lab6
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, Process?> objectProcesses = new();
        private readonly string[] objectNames = ["Object2", "Object3"];
        private const int WM_COPYDATA = 0x004A;

        [StructLayout(LayoutKind.Sequential)]
        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref COPYDATASTRUCT lParam);
           private static void SendText(Process target, string text)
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
            SendMessage(target.MainWindowHandle, WM_COPYDATA, IntPtr.Zero, ref data);
            Marshal.FreeHGlobal(data.lpData);
        }

        public Form1()
        {
            InitializeComponent();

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
            SendText(objectProcesses["Object2"]!, message);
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
    }
 }

