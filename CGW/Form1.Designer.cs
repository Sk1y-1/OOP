namespace CGW
{
    partial class Form1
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
            processorBox = new ComboBox();
            replaceBox = new TextBox();
            applyButton = new Button();
            openButton = new Button();
            saveButton = new Button();
            panel1 = new Panel();
            matchCaseBox = new CheckBox();
            findBox = new TextBox();
            label3 = new Label();
            splitContainer1 = new SplitContainer();
            inputBox = new TextBox();
            label1 = new Label();
            outputBox = new TextBox();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // processorBox
            // 
            processorBox.DropDownStyle = ComboBoxStyle.DropDownList;
            processorBox.FormattingEnabled = true;
            processorBox.Location = new Point(620, 22);
            processorBox.Name = "processorBox";
            processorBox.Size = new Size(168, 23);
            processorBox.TabIndex = 1;
            processorBox.SelectedIndexChanged += processorBox_SelectedIndexChanged;
            // 
            // replaceBox
            // 
            replaceBox.Location = new Point(118, 52);
            replaceBox.Name = "replaceBox";
            replaceBox.PlaceholderText = "Замінити:";
            replaceBox.Size = new Size(100, 23);
            replaceBox.TabIndex = 2;
            // 
            // applyButton
            // 
            applyButton.Location = new Point(698, 51);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(90, 23);
            applyButton.TabIndex = 4;
            applyButton.Text = "Застосувати";
            applyButton.UseVisualStyleBackColor = true;
            applyButton.Click += applyButton_Click;
            // 
            // openButton
            // 
            openButton.Location = new Point(12, 12);
            openButton.Name = "openButton";
            openButton.Size = new Size(75, 23);
            openButton.TabIndex = 5;
            openButton.Text = "Відкрити";
            openButton.UseVisualStyleBackColor = true;
            openButton.Click += openButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(115, 12);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(75, 23);
            saveButton.TabIndex = 6;
            saveButton.Text = "Зберегти";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(matchCaseBox);
            panel1.Controls.Add(replaceBox);
            panel1.Controls.Add(findBox);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(applyButton);
            panel1.Controls.Add(openButton);
            panel1.Controls.Add(processorBox);
            panel1.Controls.Add(saveButton);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 100);
            panel1.TabIndex = 7;
            // 
            // matchCaseBox
            // 
            matchCaseBox.AutoSize = true;
            matchCaseBox.Checked = true;
            matchCaseBox.CheckState = CheckState.Checked;
            matchCaseBox.Location = new Point(224, 56);
            matchCaseBox.Name = "matchCaseBox";
            matchCaseBox.Size = new Size(123, 19);
            matchCaseBox.TabIndex = 9;
            matchCaseBox.Text = "Врахувати регістр";
            matchCaseBox.UseVisualStyleBackColor = true;
            // 
            // findBox
            // 
            findBox.Location = new Point(12, 51);
            findBox.Name = "findBox";
            findBox.PlaceholderText = "Знайти:";
            findBox.Size = new Size(100, 23);
            findBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(547, 25);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 3;
            label3.Text = "Обробник:";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 100);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(inputBox);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(outputBox);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Size = new Size(800, 350);
            splitContainer1.SplitterDistance = 266;
            splitContainer1.TabIndex = 8;
            // 
            // inputBox
            // 
            inputBox.Dock = DockStyle.Fill;
            inputBox.Location = new Point(0, 15);
            inputBox.Multiline = true;
            inputBox.Name = "inputBox";
            inputBox.ScrollBars = ScrollBars.Vertical;
            inputBox.Size = new Size(266, 335);
            inputBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Top;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 1;
            label1.Text = "Вхідний текст:";
            // 
            // outputBox
            // 
            outputBox.Dock = DockStyle.Fill;
            outputBox.Location = new Point(0, 15);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.ScrollBars = ScrollBars.Vertical;
            outputBox.Size = new Size(530, 335);
            outputBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Top;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Результат:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ComboBox processorBox;
        private TextBox replaceBox;
        private Button applyButton;
        private Button openButton;
        private Button saveButton;
        private Panel panel1;
        private SplitContainer splitContainer1;
        private TextBox inputBox;
        private Label label1;
        private TextBox outputBox;
        private Label label2;
        private Label label3;
        private TextBox findBox;
        private CheckBox matchCaseBox;
    }
}
