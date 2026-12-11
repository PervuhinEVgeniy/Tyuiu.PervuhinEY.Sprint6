namespace Tyuiu.PervuhinEY.Sprint6.Task3.V10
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
            buttonDone_PEY = new Button();
            label2 = new Label();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox3 = new GroupBox();
            dataGridViewResult_PEY = new DataGridView();
            label1 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PEY).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonInfo_PEY);
            groupBox1.Controls.Add(buttonDone_PEY);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(801, 130);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // buttonInfo_PEY
            // 
            buttonInfo_PEY.BackColor = Color.FromArgb(255, 128, 0);
            buttonInfo_PEY.Location = new Point(587, 66);
            buttonInfo_PEY.Name = "buttonInfo_PEY";
            buttonInfo_PEY.Size = new Size(90, 58);
            buttonInfo_PEY.TabIndex = 2;
            buttonInfo_PEY.Text = "Справка";
            buttonInfo_PEY.UseVisualStyleBackColor = false;
            buttonInfo_PEY.Click += buttonInfo_PEY_Click;
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.BackColor = Color.DarkOliveGreen;
            buttonDone_PEY.Location = new Point(683, 45);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(112, 79);
            buttonDone_PEY.TabIndex = 1;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = false;
            buttonDone_PEY.Click += buttonDone_PEY_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 27);
            label2.Name = "label2";
            label2.Size = new Size(650, 25);
            label2.TabIndex = 0;
            label2.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в пятой строке на 0.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Location = new Point(0, 136);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(397, 316);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_11_23_56_58;
            pictureBox1.Location = new Point(3, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(366, 261);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridViewResult_PEY);
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(403, 136);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(398, 316);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных:";
            // 
            // dataGridViewResult_PEY
            // 
            dataGridViewResult_PEY.AllowUserToAddRows = false;
            dataGridViewResult_PEY.AllowUserToDeleteRows = false;
            dataGridViewResult_PEY.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_PEY.Location = new Point(6, 55);
            dataGridViewResult_PEY.Name = "dataGridViewResult_PEY";
            dataGridViewResult_PEY.ReadOnly = true;
            dataGridViewResult_PEY.RowHeadersVisible = false;
            dataGridViewResult_PEY.RowHeadersWidth = 62;
            dataGridViewResult_PEY.Size = new Size(360, 247);
            dataGridViewResult_PEY.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 27);
            label1.Name = "label1";
            label1.Size = new Size(89, 25);
            label1.TabIndex = 0;
            label1.Text = "Результат";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PEY).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label1;
        private DataGridView dataGridViewResult_PEY;
        private Button buttonInfo_PEY;
        private Button buttonDone_PEY;
        private Label label2;
        private PictureBox pictureBox1;
    }
}
