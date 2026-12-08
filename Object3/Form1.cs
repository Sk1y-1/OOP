using System.Globalization;
using System.Runtime.InteropServices;

namespace Object3
{
    public partial class Form1 : Form
    {
        private const int WM_DRAW = 0x8002;
        private double[] numbers = Array.Empty<double>();

        public Form1()
        {
            InitializeComponent();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_DRAW)
            {
                BeginInvoke(() =>
                {
                    ClipboardData();
                    Invalidate();
                });
            }
            base.WndProc(ref m);
        }

        private void ClipboardData()
        {
            if (!Clipboard.ContainsText()) return;

            string text = Clipboard.GetText();
            string[] parts = text.Split(
                new[] { ' ', '\n', '\r', '\t', ';' },
                StringSplitOptions.RemoveEmptyEntries);

            var parsed = new List<double>();
            foreach (string part in parts)
            {
                string normalized = part.Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                {
                    parsed.Add(val);
                }
            }

            numbers = parsed.ToArray();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (numbers.Length < 2) return;

            double min = numbers.Min();
            double max = numbers.Max();
            double range = max - min;

            if (range == 0) range = 1;

            int margin = 45;
            int left = margin;
            int right = ClientSize.Width - margin;
            int bottom = ClientSize.Height - margin;

            if (right <= left || bottom <= margin) return;

            e.Graphics.DrawLine(Pens.Black, left, margin, left, bottom);
            e.Graphics.DrawLine(Pens.Black, left, bottom, right, bottom);

            float drawHeight = ClientSize.Height - 2 * margin;
            float drawWidth = ClientSize.Width - 2 * margin;

            e.Graphics.DrawString("Y", this.Font, Brushes.Black, left - 20, margin - 15);
            e.Graphics.DrawString("X", this.Font, Brushes.Black, right + 5, bottom - 8);

            for (int j = 0; j <= 2; j++)
            {
                double value = min + range * j / 2;
                float y = bottom - (float)((value - min) / range) * drawHeight;

                e.Graphics.DrawLine(Pens.Black, left - 3, y, left + 3, y);
                e.Graphics.DrawString(value.ToString("F1"), this.Font, Brushes.Black, 2, y - 7);
            }

            float stepX = drawWidth / (numbers.Length - 1);

            for (int i = 0; i < numbers.Length; i++)
            {
                float x = left + i * stepX;

                if (i % 5 == 0 || i == numbers.Length - 1)
                {
                    e.Graphics.DrawLine(Pens.Black, x, bottom - 3, x, bottom + 3);
                    e.Graphics.DrawString(i.ToString(), this.Font, Brushes.Black, x - 5, bottom + 5);
                }
            }

            for (int i = 0; i < numbers.Length - 1; i++)
            {
                float x1 = left + i * stepX;
                float x2 = left + (i + 1) * stepX;
                float y1 = bottom - (float)((numbers[i] - min) / range) * drawHeight;
                float y2 = bottom - (float)((numbers[i + 1] - min) / range) * drawHeight;

                e.Graphics.DrawLine(Pens.Black, x1, y1, x2, y2);
            }
        }
    }
}



