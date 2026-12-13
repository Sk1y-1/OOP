namespace Lab3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            objectToolStripMenuItem = new ToolStripMenuItem();
            miPoint = new ToolStripMenuItem();
            miEllipse = new ToolStripMenuItem();
            miLine = new ToolStripMenuItem();
            miRectangle = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            godWillHelpToolStripMenuItem = new ToolStripMenuItem();
            toolStrip2 = new ToolStrip();
            tbsPoint = new ToolStripButton();
            tbsEllipse = new ToolStripButton();
            tbsLine = new ToolStripButton();
            tbsRectangle = new ToolStripButton();
            menuStrip1.SuspendLayout();
            toolStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, objectToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(48, 20);
            fileToolStripMenuItem.Text = "Файл";
            // 
            // objectToolStripMenuItem
            // 
            objectToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miPoint, miEllipse, miLine, miRectangle });
            objectToolStripMenuItem.Name = "objectToolStripMenuItem";
            objectToolStripMenuItem.Size = new Size(62, 20);
            objectToolStripMenuItem.Text = "Об'єкти";
            objectToolStripMenuItem.DropDownOpening += objectToolStripMenuItem_DropDownOpening;
            // 
            // miPoint
            // 
            miPoint.Image = (Image)resources.GetObject("miPoint.Image");
            miPoint.Name = "miPoint";
            miPoint.Size = new Size(149, 22);
            miPoint.Text = "Крапка";
            // 
            // miEllipse
            // 
            miEllipse.Image = (Image)resources.GetObject("miEllipse.Image");
            miEllipse.Name = "miEllipse";
            miEllipse.Size = new Size(149, 22);
            miEllipse.Text = "Еліпс";
            // 
            // miLine
            // 
            miLine.Image = (Image)resources.GetObject("miLine.Image");
            miLine.Name = "miLine";
            miLine.Size = new Size(149, 22);
            miLine.Text = "Лінія";
            // 
            // miRectangle
            // 
            miRectangle.Image = (Image)resources.GetObject("miRectangle.Image");
            miRectangle.Name = "miRectangle";
            miRectangle.Size = new Size(149, 22);
            miRectangle.Text = "Прямокутник";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { godWillHelpToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(61, 20);
            helpToolStripMenuItem.Text = "Довідка";
            // 
            // godWillHelpToolStripMenuItem
            // 
            godWillHelpToolStripMenuItem.Name = "godWillHelpToolStripMenuItem";
            godWillHelpToolStripMenuItem.Size = new Size(154, 22);
            godWillHelpToolStripMenuItem.Text = "Бог допоможе";
            // 
            // toolStrip2
            // 
            toolStrip2.Items.AddRange(new ToolStripItem[] { tbsPoint, tbsEllipse, tbsLine, tbsRectangle });
            toolStrip2.Location = new Point(0, 24);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(800, 25);
            toolStrip2.TabIndex = 1;
            toolStrip2.Text = "toolStrip2";
            // 
            // tbsPoint
            // 
            tbsPoint.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsPoint.Image = (Image)resources.GetObject("tbsPoint.Image");
            tbsPoint.ImageTransparentColor = Color.Magenta;
            tbsPoint.Name = "tbsPoint";
            tbsPoint.Size = new Size(23, 22);
            tbsPoint.Text = "toolStripButton1";
            tbsPoint.ToolTipText = "крапка";
            // 
            // tbsEllipse
            // 
            tbsEllipse.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsEllipse.Image = (Image)resources.GetObject("tbsEllipse.Image");
            tbsEllipse.ImageTransparentColor = Color.Magenta;
            tbsEllipse.Name = "tbsEllipse";
            tbsEllipse.Size = new Size(23, 22);
            tbsEllipse.Text = "toolStripButton2";
            tbsEllipse.ToolTipText = "еліпс";
            // 
            // tbsLine
            // 
            tbsLine.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsLine.Image = (Image)resources.GetObject("tbsLine.Image");
            tbsLine.ImageTransparentColor = Color.Magenta;
            tbsLine.Name = "tbsLine";
            tbsLine.Size = new Size(23, 22);
            tbsLine.Text = "toolStripButton3";
            tbsLine.ToolTipText = "лінія";
            // 
            // tbsRectangle
            // 
            tbsRectangle.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsRectangle.Image = (Image)resources.GetObject("tbsRectangle.Image");
            tbsRectangle.ImageTransparentColor = Color.Magenta;
            tbsRectangle.Name = "tbsRectangle";
            tbsRectangle.Size = new Size(23, 22);
            tbsRectangle.Text = "toolStripButton4";
            tbsRectangle.ToolTipText = "прямокутник";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip2);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem objectToolStripMenuItem;
        private ToolStripMenuItem miPoint;
        private ToolStripMenuItem miEllipse;
        private ToolStripMenuItem miLine;
        private ToolStripMenuItem miRectangle;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem godWillHelpToolStripMenuItem;
        private ToolStrip toolStrip2;
        private ToolStripButton tbsPoint;
        private ToolStripButton tbsEllipse;
        private ToolStripButton tbsLine;
        private ToolStripButton tbsRectangle;
    }
}
