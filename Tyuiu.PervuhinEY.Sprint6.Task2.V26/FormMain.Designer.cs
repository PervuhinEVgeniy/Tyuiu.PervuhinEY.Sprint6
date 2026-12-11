namespace Tyuiu.PervuhinEY.Sprint6.Task2.V26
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
            textBox1 = new TextBox();
            groupBoxVvod_PEY = new GroupBox();
            labelEnd_PEY = new Label();
            labelVvod_PEY = new Label();
            textBoxEnd_PEY = new TextBox();
            textBoxStart_PEY = new TextBox();
            groupBoxRes_PEY = new GroupBox();
            dataGridViewTask_PEY = new DataGridView();
            labelRes_PEY = new Label();
            buttonHelp_PEY = new Button();
            buttonDone_PEY = new Button();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBoxVvod_PEY.SuspendLayout();
            groupBoxRes_PEY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask_PEY).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(343, 211);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(331, 179);
            textBox1.TabIndex = 0;
            textBox1.Text = "Протабулировать функцию на заданном диапазоне. Результат вывести в DataGridView и построить график функции.\r\n";
            // 
            // groupBoxVvod_PEY
            // 
            groupBoxVvod_PEY.Controls.Add(labelEnd_PEY);
            groupBoxVvod_PEY.Controls.Add(labelVvod_PEY);
            groupBoxVvod_PEY.Controls.Add(textBoxEnd_PEY);
            groupBoxVvod_PEY.Controls.Add(textBoxStart_PEY);
            groupBoxVvod_PEY.Location = new Point(12, 229);
            groupBoxVvod_PEY.Name = "groupBoxVvod_PEY";
            groupBoxVvod_PEY.Size = new Size(259, 209);
            groupBoxVvod_PEY.TabIndex = 1;
            groupBoxVvod_PEY.TabStop = false;
            groupBoxVvod_PEY.Text = "Ввод данных";
            // 
            // labelEnd_PEY
            // 
            labelEnd_PEY.AutoSize = true;
            labelEnd_PEY.Location = new Point(25, 124);
            labelEnd_PEY.Name = "labelEnd_PEY";
            labelEnd_PEY.Size = new Size(91, 20);
            labelEnd_PEY.TabIndex = 3;
            labelEnd_PEY.Text = "Конец шага";
            // 
            // labelVvod_PEY
            // 
            labelVvod_PEY.AutoSize = true;
            labelVvod_PEY.Location = new Point(22, 30);
            labelVvod_PEY.Name = "labelVvod_PEY";
            labelVvod_PEY.Size = new Size(85, 20);
            labelVvod_PEY.TabIndex = 2;
            labelVvod_PEY.Text = "Старт шага";
            // 
            // textBoxEnd_PEY
            // 
            textBoxEnd_PEY.Location = new Point(25, 147);
            textBoxEnd_PEY.Name = "textBoxEnd_PEY";
            textBoxEnd_PEY.Size = new Size(125, 27);
            textBoxEnd_PEY.TabIndex = 1;
            textBoxEnd_PEY.Text = "5";
            // 
            // textBoxStart_PEY
            // 
            textBoxStart_PEY.Location = new Point(22, 53);
            textBoxStart_PEY.Name = "textBoxStart_PEY";
            textBoxStart_PEY.Size = new Size(125, 27);
            textBoxStart_PEY.TabIndex = 0;
            textBoxStart_PEY.Text = "-5";
            // 
            // groupBoxRes_PEY
            // 
            groupBoxRes_PEY.Controls.Add(dataGridViewTask_PEY);
            groupBoxRes_PEY.Controls.Add(labelRes_PEY);
            groupBoxRes_PEY.Location = new Point(393, 12);
            groupBoxRes_PEY.Name = "groupBoxRes_PEY";
            groupBoxRes_PEY.Size = new Size(386, 426);
            groupBoxRes_PEY.TabIndex = 2;
            groupBoxRes_PEY.TabStop = false;
            groupBoxRes_PEY.Text = "Вывод данных";
            // 
            // dataGridViewTask_PEY
            // 
            dataGridViewTask_PEY.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask_PEY.ColumnHeadersVisible = false;
            dataGridViewTask_PEY.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewTask_PEY.Location = new Point(28, 61);
            dataGridViewTask_PEY.Name = "dataGridViewTask_PEY";
            dataGridViewTask_PEY.RowHeadersVisible = false;
            dataGridViewTask_PEY.RowHeadersWidth = 51;
            dataGridViewTask_PEY.Size = new Size(341, 347);
            dataGridViewTask_PEY.TabIndex = 1;
            // 
            // labelRes_PEY
            // 
            labelRes_PEY.AutoSize = true;
            labelRes_PEY.Location = new Point(28, 38);
            labelRes_PEY.Name = "labelRes_PEY";
            labelRes_PEY.Size = new Size(75, 20);
            labelRes_PEY.TabIndex = 0;
            labelRes_PEY.Text = "Результат";
            // 
            // buttonHelp_PEY
            // 
            buttonHelp_PEY.BackColor = SystemColors.ActiveCaption;
            buttonHelp_PEY.Location = new Point(290, 274);
            buttonHelp_PEY.Name = "buttonHelp_PEY";
            buttonHelp_PEY.Size = new Size(73, 45);
            buttonHelp_PEY.TabIndex = 3;
            buttonHelp_PEY.Text = "???";
            buttonHelp_PEY.UseVisualStyleBackColor = false;
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.BackColor = Color.FromArgb(128, 255, 128);
            buttonDone_PEY.Location = new Point(277, 353);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(100, 67);
            buttonDone_PEY.TabIndex = 4;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = false;
            buttonDone_PEY.Click += buttonDone_PEY_Click;
            // 
            // Column1
            // 
            Column1.HeaderText = "Column1";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Column2";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDone_PEY);
            Controls.Add(buttonHelp_PEY);
            Controls.Add(groupBoxRes_PEY);
            Controls.Add(groupBoxVvod_PEY);
            Controls.Add(groupBox1);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 26 | Первухин Е.Ю.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxVvod_PEY.ResumeLayout(false);
            groupBoxVvod_PEY.PerformLayout();
            groupBoxRes_PEY.ResumeLayout(false);
            groupBoxRes_PEY.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask_PEY).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private GroupBox groupBoxVvod_PEY;
        private Label labelEnd_PEY;
        private Label labelVvod_PEY;
        private TextBox textBoxEnd_PEY;
        private TextBox textBoxStart_PEY;
        private GroupBox groupBoxRes_PEY;
        private DataGridView dataGridViewTask_PEY;
        private Label labelRes_PEY;
        private Button buttonHelp_PEY;
        private Button buttonDone_PEY;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}
