namespace Lab6
{
    partial class InputDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            nNumeric = new NumericUpDown();
            nMin = new NumericUpDown();
            nMax = new NumericUpDown();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)nNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nMax).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(16, 15);
            label1.TabIndex = 0;
            label1.Text = "N";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 43);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 1;
            label2.Text = "Min";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 74);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 2;
            label3.Text = "Max";
            // 
            // nNumeric
            // 
            nNumeric.Location = new Point(90, 12);
            nNumeric.Name = "nNumeric";
            nNumeric.Size = new Size(120, 23);
            nNumeric.TabIndex = 3;
            // 
            // nMin
            // 
            nMin.DecimalPlaces = 2;
            nMin.Location = new Point(90, 41);
            nMin.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nMin.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            nMin.Name = "nMin";
            nMin.Size = new Size(120, 23);
            nMin.TabIndex = 4;
            // 
            // nMax
            // 
            nMax.Location = new Point(90, 72);
            nMax.Name = "nMax";
            nMax.Size = new Size(120, 23);
            nMax.TabIndex = 5;
            // 
            // button1
            // 
            button1.DialogResult = DialogResult.OK;
            button1.Location = new Point(12, 113);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Ok";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.DialogResult = DialogResult.Cancel;
            button2.Location = new Point(135, 113);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "Cancel";
            button2.UseVisualStyleBackColor = true;
            // 
            // InputDialog
            // 
            AcceptButton = button1;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = button2;
            ClientSize = new Size(920, 458);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(nMax);
            Controls.Add(nMin);
            Controls.Add(nNumeric);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "InputDialog";
            Text = "InputDialog";
            ((System.ComponentModel.ISupportInitialize)nNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)nMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)nMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown nNumeric;
        private NumericUpDown nMin;
        private NumericUpDown nMax;
        private Button button1;
        private Button button2;
    }
}
