
namespace CGW
{

    public partial class Form1 : Form
    {
        private readonly List<TextProcess> processes = new();
        private readonly TextDocument doc = new();
        public Form1()
        {
            InitializeComponent();
            processes.Add(new UpperCaseProcess());
            processes.Add(new LowerCaseProcess());
            processes.Add(new WordCountProcess());
            processes.Add(new SortLinesProcess());
            processes.Add(new ReverseLinesProcess());
            processes.Add(new ReplaceProcess());
            processes.Add(new RemoveDuplicateLinesProcess());
            processes.Add(new Base64EncodeProcess());
            processes.Add(new Base64DecodeProcess());
            processes.Add(new CompositeChainProcess(
                new UpperCaseProcess(),
                new ReverseLinesProcess(),
                new RemoveDuplicateLinesProcess()
                ));
            


            foreach (TextProcess process in processes)
            {
                processorBox.Items.Add(process);
            }
            if (processorBox.Items.Count > 0)
                processorBox.SelectedIndex = 0;
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            if (processorBox.SelectedItem is not TextProcess selectedProcess)
                return;

            if (selectedProcess is ReplaceProcess r)
            {
                r.FindText = findBox.Text;
                r.ReplaceText = replaceBox.Text;
                r.MatchCase = matchCaseBox.Checked;
            }
           
            else if (selectedProcess is RemoveDuplicateLinesProcess rd)
                rd.MatchCase = matchCaseBox.Checked;

            outputBox.Text = selectedProcess.Process(inputBox.Text);
        }

        private void processorBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isReplace = processorBox.SelectedItem is ReplaceProcess;
            bool isRemoveDuplicates = processorBox.SelectedItem is RemoveDuplicateLinesProcess;
            
            findBox.Enabled = isReplace;
            replaceBox.Enabled = isReplace;
            matchCaseBox.Enabled = isReplace || isRemoveDuplicates;
        }

        private void openButton_Click(object sender, EventArgs e)
        {

            using OpenFileDialog openDialog = new()
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                inputBox.Text = doc.LoadFile(openDialog.FileName);
            }

            catch (Exception ex)
            {
                MessageBox.Show($" Failed to open file: {ex.Message}");
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {

            using SaveFileDialog saveDialog = new()
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                doc.SaveFile(saveDialog.FileName, outputBox.Text);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

