
namespace CGW
{

    public partial class Form1 : Form
    {
        private readonly List<TextProcess> processes = new();
        public Form1()
        {
            InitializeComponent();
            processes.Add(new UpperCaseProcess());
            processes.Add(new LowerCaseProcess());
            processes.Add(new WordCountProcess());
            processes.Add(new SortLinesProcess());
            processes.Add(new ReverseLinesProcess());
            processes.Add(new ReplaceProcess());

            foreach (TextProcess process in processes)
            {
                processorBox.Items.Add(process);
            }
            if (processorBox.Items.Count > 0)
                processorBox.SelectedIndex = 0;
        }

        private void processorBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isReplace = processorBox.SelectedItem is ReplaceProcess;
            findBox.Enabled = isReplace;
            replaceBox.Enabled = isReplace;
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            if (processorBox.SelectedItem is not TextProcess selectedProcess)
                return;

            if (selectedProcess is ReplaceProcess r)
            {
                r.FindText = findBox.Text;
                r.ReplaceText = replaceBox.Text;
            }
            outputBox.Text = selectedProcess.Process(inputBox.Text);
        }
    }
}

