
using System.Runtime.InteropServices;
using System.Text;

namespace Object2
{
    public partial class Form1 : Form
    {
        private const int WM_COPYDATA = 0x004A;
        private const int WM_OBJECT2_READY = 0x8001;

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr lParam, IntPtr wParam);

        [StructLayout(LayoutKind.Sequential)]

        private struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        public Form1()
        {
            InitializeComponent();

        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COPYDATA)
            {
                IntPtr owner = m.WParam;
                COPYDATASTRUCT data = Marshal.PtrToStructure<COPYDATASTRUCT>(m.LParam);
                string text = Marshal.PtrToStringUni(data.lpData, data.cbData / 2);

                string[] parts = text.Split(' ');
                if (parts.Length == 3)
                {

                    int n = int.Parse(parts[0]);
                    double min = double.Parse(parts[1]);
                    double max = double.Parse(parts[2]);
                    BeginInvoke(() =>
                    {
                        Randomizer(n, min, max);

                        if (owner != IntPtr.Zero) PostMessage(owner, WM_OBJECT2_READY, IntPtr.Zero, IntPtr.Zero);
                    });
                }
            }
            base.WndProc(ref m);
        }
        private void Randomizer(int n, double min, double max)
        {
            Random r = new();
            List<double> randomNumbers = new();

            for (int i = 0; i < n; i++)
            {
                double randomNumber = min + r.NextDouble() * (max - min);
                randomNumbers.Add(randomNumber);
            }

            StringBuilder text = new();
            for (int i = 0; i < randomNumbers.Count; i++)
            {
                text.Append($"{randomNumbers[i],10:F2}");

                if ((i + 1) % 4 == 0) text.AppendLine();

            }
            string result = text.ToString();
            outputTextBox.Text = result;

            if (!string.IsNullOrEmpty(result))
                Clipboard.SetText(result);
        }
    }
}
