namespace Tyuiu.PervuhinEY.Sprint6.Task6.V27
{
    partial class FormMain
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
            groupBox1 = new GroupBox();
            buttonInfo_PEY = new Button();
            groupBox2 = new GroupBox();
            buttonDone_PEY = new Button();
            buttonLoadFile_PEY = new Button();
            textBoxIn_PEY = new TextBox();
            groupBox3 = new GroupBox();
            textBoxOut_PEY = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(buttonInfo_PEY);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(799, 160);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // buttonInfo_PEY
            // 
            buttonInfo_PEY.Location = new Point(716, 108);
            buttonInfo_PEY.Name = "buttonInfo_PEY";
            buttonInfo_PEY.Size = new Size(62, 50);
            buttonInfo_PEY.TabIndex = 3;
            buttonInfo_PEY.Text = "?";
            buttonInfo_PEY.UseVisualStyleBackColor = true;
            buttonInfo_PEY.Click += buttonInfo_PEY_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonDone_PEY);
            groupBox2.Controls.Add(buttonLoadFile_PEY);
            groupBox2.Controls.Add(textBoxIn_PEY);
            groupBox2.Location = new Point(0, 166);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(399, 289);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных:";
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.Location = new Point(141, 42);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(112, 71);
            buttonDone_PEY.TabIndex = 2;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = true;
            buttonDone_PEY.Click += buttonDone_PEY_Click;
            // 
            // buttonLoadFile_PEY
            // 
            buttonLoadFile_PEY.Location = new Point(23, 42);
            buttonLoadFile_PEY.Name = "buttonLoadFile_PEY";
            buttonLoadFile_PEY.Size = new Size(112, 71);
            buttonLoadFile_PEY.TabIndex = 1;
            buttonLoadFile_PEY.Text = "Загрузить файл";
            buttonLoadFile_PEY.UseVisualStyleBackColor = true;
            buttonLoadFile_PEY.Click += buttonLoadFile_PEY_Click;
            // 
            // textBoxIn_PEY
            // 
            textBoxIn_PEY.Location = new Point(23, 119);
            textBoxIn_PEY.Multiline = true;
            textBoxIn_PEY.Name = "textBoxIn_PEY";
            textBoxIn_PEY.ScrollBars = ScrollBars.Vertical;
            textBoxIn_PEY.Size = new Size(342, 153);
            textBoxIn_PEY.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxOut_PEY);
            groupBox3.Location = new Point(405, 166);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(394, 289);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных:";
            // 
            // textBoxOut_PEY
            // 
            textBoxOut_PEY.Location = new Point(34, 119);
            textBoxOut_PEY.Multiline = true;
            textBoxOut_PEY.Name = "textBoxOut_PEY";
            textBoxOut_PEY.ScrollBars = ScrollBars.Vertical;
            textBoxOut_PEY.Size = new Size(349, 153);
            textBoxOut_PEY.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_15_03_19_50;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(775, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox textBoxIn_PEY;
        private GroupBox groupBox3;
        private TextBox textBoxOut_PEY;
        private Button buttonInfo_PEY;
        private Button buttonDone_PEY;
        private Button buttonLoadFile_PEY;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox1;
    }
}
