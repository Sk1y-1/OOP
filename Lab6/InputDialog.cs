

namespace Lab6
{
    public partial class InputDialog : Form
    {

        public int N => (int)nNumeric.Value;
        public double Min => (double)nMin.Value;
        public double Max => (double)nMax.Value;

        public InputDialog()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
  
