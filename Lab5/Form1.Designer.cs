using System.Xml.Linq;

namespace Lab5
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
            toolStrip2 = new ToolStrip();
            tbsPoint = new ToolStripButton();
            tbsEllipse = new ToolStripButton();
            tbsLine = new ToolStripButton();
            tbsRectangle = new ToolStripButton();
            tbsNodeLine = new ToolStripButton();
            tbsCubeCascade = new ToolStripButton();
            fileToolStripMenuItem = new ToolStripMenuItem();
            objectToolStripMenuItem = new ToolStripMenuItem();
            miPoint = new ToolStripMenuItem();
            miEllipse = new ToolStripMenuItem();
            miLine = new ToolStripMenuItem();
            miRectangle = new ToolStripMenuItem();
            miNodeLine = new ToolStripMenuItem();
            miCubeCascade = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            godWillHelpToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            еToolStripMenuItem = new ToolStripMenuItem();
            зберегтиToolStripMenuItem = new ToolStripMenuItem();
            toolStrip2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip2
            // 
            toolStrip2.Items.AddRange(new ToolStripItem[] { tbsPoint, tbsEllipse, tbsLine, tbsRectangle, tbsNodeLine, tbsCubeCascade });
            toolStrip2.Location = new Point(0, 24);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(800, 25);
            toolStrip2.TabIndex = 1;
            toolStrip2.Text = "toolStrip2";
            // 
            // tbsPoint
            // 
            tbsPoint.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsPoint.ImageTransparentColor = Color.Magenta;
            tbsPoint.Name = "tbsPoint";
            tbsPoint.Size = new Size(23, 22);
            tbsPoint.Text = "toolStripButton1";
            tbsPoint.ToolTipText = "Крапка";
            // 
            // tbsEllipse
            // 
            tbsEllipse.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsEllipse.ImageTransparentColor = Color.Magenta;
            tbsEllipse.Name = "tbsEllipse";
            tbsEllipse.Size = new Size(23, 22);
            tbsEllipse.Text = "toolStripButton2";
            tbsEllipse.ToolTipText = "Еліпс";
            // 
            // tbsLine
            // 
            tbsLine.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsLine.ImageTransparentColor = Color.Magenta;
            tbsLine.Name = "tbsLine";
            tbsLine.Size = new Size(23, 22);
            tbsLine.Text = "toolStripButton3";
            tbsLine.ToolTipText = "Лінія";
            // 
            // tbsRectangle
            // 
            tbsRectangle.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsRectangle.ImageTransparentColor = Color.Magenta;
            tbsRectangle.Name = "tbsRectangle";
            tbsRectangle.Size = new Size(23, 22);
            tbsRectangle.Text = "toolStripButton4";
            tbsRectangle.ToolTipText = "Прямокутник";
            // 
            // tbsNodeLine
            // 
            tbsNodeLine.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsNodeLine.ImageTransparentColor = Color.Magenta;
            tbsNodeLine.Name = "tbsNodeLine";
            tbsNodeLine.Size = new Size(23, 22);
            tbsNodeLine.Text = "toolStripButton1";
            tbsNodeLine.ToolTipText = "Лінія з кружечками";
            // 
            // tbsCubeCascade
            // 
            tbsCubeCascade.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tbsCubeCascade.ImageTransparentColor = Color.Magenta;
            tbsCubeCascade.Name = "tbsCubeCascade";
            tbsCubeCascade.Size = new Size(23, 22);
            tbsCubeCascade.Text = "toolStripButton1";
            tbsCubeCascade.ToolTipText = "Кубічний каскад";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { зберегтиToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(48, 20);
            fileToolStripMenuItem.Text = "Файл";
            // 
            // objectToolStripMenuItem
            // 
            objectToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { miPoint, miEllipse, miLine, miRectangle, miNodeLine, miCubeCascade });
            objectToolStripMenuItem.Name = "objectToolStripMenuItem";
            objectToolStripMenuItem.Size = new Size(62, 20);
            objectToolStripMenuItem.Text = "Об'єкти";
            objectToolStripMenuItem.DropDownOpening += objectToolStripMenuItem_DropDownOpening;
            // 
            // miPoint
            // 
            miPoint.Name = "miPoint";
            miPoint.Size = new Size(164, 22);
            miPoint.Text = "Крапка";
            // 
            // miEllipse
            // 
            miEllipse.Name = "miEllipse";
            miEllipse.Size = new Size(164, 22);
            miEllipse.Text = "Еліпс";
            // 
            // miLine
            // 
            miLine.Name = "miLine";
            miLine.Size = new Size(164, 22);
            miLine.Text = "Лінія";
            // 
            // miRectangle
            // 
            miRectangle.Name = "miRectangle";
            miRectangle.Size = new Size(164, 22);
            miRectangle.Text = "Прямокутник";
            // 
            // miNodeLine
            // 
            miNodeLine.Name = "miNodeLine";
            miNodeLine.Size = new Size(164, 22);
            miNodeLine.Text = "Лінія з точками";
            // 
            // miCubeCascade
            // 
            miCubeCascade.Name = "miCubeCascade";
            miCubeCascade.Size = new Size(164, 22);
            miCubeCascade.Text = "Кубічний каскад";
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
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, objectToolStripMenuItem, helpToolStripMenuItem, еToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // еToolStripMenuItem
            // 
            еToolStripMenuItem.Name = "еToolStripMenuItem";
            еToolStripMenuItem.Size = new Size(66, 20);
            еToolStripMenuItem.Text = "Таблиця";
            еToolStripMenuItem.Click += таблицяToolStripMenuItem_Click;
            // 
            // зберегтиToolStripMenuItem
            // 
            зберегтиToolStripMenuItem.Name = "зберегтиToolStripMenuItem";
            зберегтиToolStripMenuItem.Size = new Size(180, 22);
            зберегтиToolStripMenuItem.Text = "Зберегти";
            зберегтиToolStripMenuItem.Click += зберегтиToolStripMenuItem_Click;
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
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStrip toolStrip2;
        private ToolStripButton tbsPoint;
        private ToolStripButton tbsEllipse;
        private ToolStripButton tbsLine;
        private ToolStripButton tbsRectangle;
        private ToolStripButton tbsNodeLine;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem objectToolStripMenuItem;
        private ToolStripMenuItem miPoint;
        private ToolStripMenuItem miEllipse;
        private ToolStripMenuItem miLine;
        private ToolStripMenuItem miRectangle;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem godWillHelpToolStripMenuItem;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem miNodeLine;
        private ToolStripButton tbsCubeCascade;
        private ToolStripMenuItem miCubeCascade;
        private ToolStripMenuItem еToolStripMenuItem;
        private ToolStripMenuItem зберегтиToolStripMenuItem;
    }
}