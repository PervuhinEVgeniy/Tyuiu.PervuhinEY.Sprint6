namespace Tyuiu.PervuhinEY.Sprint6.Task5.V5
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            buttonOpenFile_PEY = new Button();
            buttonInfo_PEY = new Button();
            buttonDone_PEY = new Button();
            groupBox2 = new GroupBox();
            chartResult_PEY = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewResult_PEY = new DataGridView();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult_PEY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PEY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(buttonOpenFile_PEY);
            groupBox1.Controls.Add(buttonInfo_PEY);
            groupBox1.Controls.Add(buttonDone_PEY);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(948, 150);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие:";
            // 
            // buttonOpenFile_PEY
            // 
            buttonOpenFile_PEY.Location = new Point(651, 70);
            buttonOpenFile_PEY.Name = "buttonOpenFile_PEY";
            buttonOpenFile_PEY.Size = new Size(111, 80);
            buttonOpenFile_PEY.TabIndex = 0;
            buttonOpenFile_PEY.Text = "Открыть файл";
            buttonOpenFile_PEY.UseVisualStyleBackColor = true;
            buttonOpenFile_PEY.Click += buttonOpenFile_PEY_Click;
            // 
            // buttonInfo_PEY
            // 
            buttonInfo_PEY.Location = new Point(891, 99);
            buttonInfo_PEY.Name = "buttonInfo_PEY";
            buttonInfo_PEY.Size = new Size(51, 45);
            buttonInfo_PEY.TabIndex = 2;
            buttonInfo_PEY.Text = "?";
            buttonInfo_PEY.UseVisualStyleBackColor = true;
            buttonInfo_PEY.Click += buttonInfo_PEY_Click;
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.Location = new Point(768, 70);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(117, 80);
            buttonDone_PEY.TabIndex = 1;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = true;
            buttonDone_PEY.Click += buttonDone_PEY_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chartResult_PEY);
            groupBox2.Controls.Add(dataGridViewResult_PEY);
            groupBox2.Location = new Point(0, 156);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(942, 335);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных:";
            // 
            // chartResult_PEY
            // 
            chartArea1.Name = "ChartArea1";
            chartResult_PEY.ChartAreas.Add(chartArea1);
            chartResult_PEY.Location = new Point(345, 30);
            chartResult_PEY.Name = "chartResult_PEY";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            chartResult_PEY.Series.Add(series1);
            chartResult_PEY.Size = new Size(591, 308);
            chartResult_PEY.TabIndex = 1;
            chartResult_PEY.Text = "chart1";
            // 
            // dataGridViewResult_PEY
            // 
            dataGridViewResult_PEY.AllowUserToAddRows = false;
            dataGridViewResult_PEY.AllowUserToDeleteRows = false;
            dataGridViewResult_PEY.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_PEY.Location = new Point(21, 30);
            dataGridViewResult_PEY.Name = "dataGridViewResult_PEY";
            dataGridViewResult_PEY.ReadOnly = true;
            dataGridViewResult_PEY.RowHeadersWidth = 62;
            dataGridViewResult_PEY.Size = new Size(296, 308);
            dataGridViewResult_PEY.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._2026_12_14_14_43_47;
            pictureBox1.Location = new Point(3, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(642, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 493);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartResult_PEY).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_PEY).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button buttonOpenFile_PEY;
        private Button buttonInfo_PEY;
        private Button buttonDone_PEY;
        private GroupBox groupBox2;
        private DataGridView dataGridViewResult_PEY;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_PEY;
        private PictureBox pictureBox1;
    }
}
