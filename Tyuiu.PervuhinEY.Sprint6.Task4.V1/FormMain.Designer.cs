namespace Tyuiu.PervuhinEY.Sprint6.Task4.V1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            buttonHelp_PEY = new Button();
            buttonDone_PEY = new Button();
            buttonSave_PEY = new Button();
            Task = new GroupBox();
            textBoxStart_PEY = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBoxEnd_PEY = new TextBox();
            groupBoxTask = new GroupBox();
            textBox2 = new TextBox();
            panel2 = new Panel();
            groupBoxRes = new GroupBox();
            textBoxRes_PEY = new TextBox();
            panel3 = new Panel();
            chartFunction_PEY = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            Task.SuspendLayout();
            groupBoxTask.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxRes.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_PEY).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonHelp_PEY);
            panel1.Controls.Add(buttonDone_PEY);
            panel1.Controls.Add(buttonSave_PEY);
            panel1.Controls.Add(Task);
            panel1.Controls.Add(groupBoxTask);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 125);
            panel1.TabIndex = 0;
            // 
            // buttonHelp_PEY
            // 
            buttonHelp_PEY.BackColor = Color.FromArgb(255, 224, 192);
            buttonHelp_PEY.Location = new Point(653, 9);
            buttonHelp_PEY.Name = "buttonHelp_PEY";
            buttonHelp_PEY.Size = new Size(94, 29);
            buttonHelp_PEY.TabIndex = 7;
            buttonHelp_PEY.Text = "???";
            buttonHelp_PEY.UseVisualStyleBackColor = false;
            buttonHelp_PEY.Click += buttonHelp_PEY_Click_1;
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.BackColor = Color.Lime;
            buttonDone_PEY.Location = new Point(708, 43);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(80, 67);
            buttonDone_PEY.TabIndex = 5;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = false;
            buttonDone_PEY.Click += buttonDone_PEY_Click_1;
            // 
            // buttonSave_PEY
            // 
            buttonSave_PEY.BackColor = SystemColors.ActiveCaption;
            buttonSave_PEY.Location = new Point(613, 43);
            buttonSave_PEY.Name = "buttonSave_PEY";
            buttonSave_PEY.Size = new Size(89, 67);
            buttonSave_PEY.TabIndex = 6;
            buttonSave_PEY.Text = "Сохранить";
            buttonSave_PEY.UseVisualStyleBackColor = false;
            buttonSave_PEY.Click += buttonSave_PEY_Click_1;
            // 
            // Task
            // 
            Task.Controls.Add(textBoxStart_PEY);
            Task.Controls.Add(label1);
            Task.Controls.Add(label2);
            Task.Controls.Add(textBoxEnd_PEY);
            Task.Dock = DockStyle.Left;
            Task.Location = new Point(285, 0);
            Task.Name = "Task";
            Task.Size = new Size(322, 125);
            Task.TabIndex = 1;
            Task.TabStop = false;
            Task.Text = "Ввод данных";
            // 
            // textBoxStart_PEY
            // 
            textBoxStart_PEY.Location = new Point(6, 83);
            textBoxStart_PEY.Name = "textBoxStart_PEY";
            textBoxStart_PEY.Size = new Size(125, 27);
            textBoxStart_PEY.TabIndex = 3;
            textBoxStart_PEY.Text = "-5";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 50);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 1;
            label1.Text = "Старт шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(149, 50);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 2;
            label2.Text = "Конец шага";
            // 
            // textBoxEnd_PEY
            // 
            textBoxEnd_PEY.Location = new Point(149, 83);
            textBoxEnd_PEY.Name = "textBoxEnd_PEY";
            textBoxEnd_PEY.Size = new Size(125, 27);
            textBoxEnd_PEY.TabIndex = 4;
            textBoxEnd_PEY.Text = "5";
            // 
            // groupBoxTask
            // 
            groupBoxTask.Controls.Add(textBox2);
            groupBoxTask.Dock = DockStyle.Left;
            groupBoxTask.Location = new Point(0, 0);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(285, 125);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Left;
            textBox2.Location = new Point(3, 23);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Size = new Size(272, 99);
            textBox2.TabIndex = 0;
            textBox2.Text = resources.GetString("textBox2.Text");
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBoxRes);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 125);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 325);
            panel2.TabIndex = 1;
            // 
            // groupBoxRes
            // 
            groupBoxRes.Controls.Add(textBoxRes_PEY);
            groupBoxRes.Dock = DockStyle.Fill;
            groupBoxRes.Location = new Point(0, 0);
            groupBoxRes.Name = "groupBoxRes";
            groupBoxRes.Size = new Size(250, 325);
            groupBoxRes.TabIndex = 0;
            groupBoxRes.TabStop = false;
            groupBoxRes.Text = "Вывод";
            // 
            // textBoxRes_PEY
            // 
            textBoxRes_PEY.Dock = DockStyle.Fill;
            textBoxRes_PEY.Location = new Point(3, 23);
            textBoxRes_PEY.Multiline = true;
            textBoxRes_PEY.Name = "textBoxRes_PEY";
            textBoxRes_PEY.Size = new Size(244, 299);
            textBoxRes_PEY.TabIndex = 0;
            textBoxRes_PEY.TextChanged += textBoxRes_PEY_TextChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(chartFunction_PEY);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(250, 125);
            panel3.Name = "panel3";
            panel3.Size = new Size(550, 325);
            panel3.TabIndex = 2;
            // 
            // chartFunction_PEY
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_PEY.ChartAreas.Add(chartArea1);
            chartFunction_PEY.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartFunction_PEY.Legends.Add(legend1);
            chartFunction_PEY.Location = new Point(0, 0);
            chartFunction_PEY.Name = "chartFunction_PEY";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_PEY.Series.Add(series1);
            chartFunction_PEY.Size = new Size(550, 325);
            chartFunction_PEY.TabIndex = 0;
            chartFunction_PEY.Text = "chartFunction";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 1 | Первухин Е.Ю.";
            panel1.ResumeLayout(false);
            Task.ResumeLayout(false);
            Task.PerformLayout();
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            panel2.ResumeLayout(false);
            groupBoxRes.ResumeLayout(false);
            groupBoxRes.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_PEY).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBoxTask;
        private Panel panel2;
        private GroupBox groupBoxRes;
        private Panel panel3;
        private Button buttonHelp_PEY;
        private Button buttonDone_PEY;
        private Button buttonSave_PEY;
        private GroupBox Task;
        private TextBox textBoxStart_PEY;
        private Label label1;
        private Label label2;
        private TextBox textBoxEnd_PEY;
        private TextBox textBox2;
        private TextBox textBoxRes_PEY;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_PEY;
    }
}
