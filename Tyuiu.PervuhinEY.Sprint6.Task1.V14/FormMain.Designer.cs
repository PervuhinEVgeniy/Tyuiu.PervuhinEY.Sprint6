namespace Tyuiu.PervuhinEY.Sprint6.Task1.V14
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
            groupBoxTask_PEY = new GroupBox();
            textBox1 = new TextBox();
            groupBoxVvod_PEY = new GroupBox();
            labelEnd_PEY = new Label();
            labelStart_PEY = new Label();
            textBoxEnd = new TextBox();
            textBoxStart = new TextBox();
            groupBoxRes_PEY = new GroupBox();
            labelRes_PEY = new Label();
            textBoxRes = new TextBox();
            buttonHelp_PEY = new Button();
            buttonDone_PEY = new Button();
            groupBoxTask_PEY.SuspendLayout();
            groupBoxVvod_PEY.SuspendLayout();
            groupBoxRes_PEY.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_PEY
            // 
            groupBoxTask_PEY.Controls.Add(textBox1);
            groupBoxTask_PEY.Location = new Point(12, 12);
            groupBoxTask_PEY.Name = "groupBoxTask_PEY";
            groupBoxTask_PEY.Size = new Size(436, 265);
            groupBoxTask_PEY.TabIndex = 0;
            groupBoxTask_PEY.TabStop = false;
            groupBoxTask_PEY.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(422, 224);
            textBox1.TabIndex = 0;
            textBox1.Text = "Протабулировать функцию на заданном диапазоне. Результат записать в виде таблицы";
            // 
            // groupBoxVvod_PEY
            // 
            groupBoxVvod_PEY.Controls.Add(labelEnd_PEY);
            groupBoxVvod_PEY.Controls.Add(labelStart_PEY);
            groupBoxVvod_PEY.Controls.Add(textBoxEnd);
            groupBoxVvod_PEY.Controls.Add(textBoxStart);
            groupBoxVvod_PEY.Location = new Point(12, 283);
            groupBoxVvod_PEY.Name = "groupBoxVvod_PEY";
            groupBoxVvod_PEY.Size = new Size(309, 155);
            groupBoxVvod_PEY.TabIndex = 1;
            groupBoxVvod_PEY.TabStop = false;
            groupBoxVvod_PEY.Text = "Ввод данных";
            // 
            // labelEnd_PEY
            // 
            labelEnd_PEY.AutoSize = true;
            labelEnd_PEY.Location = new Point(178, 60);
            labelEnd_PEY.Name = "labelEnd_PEY";
            labelEnd_PEY.Size = new Size(91, 20);
            labelEnd_PEY.TabIndex = 3;
            labelEnd_PEY.Text = "Конец шага";
            // 
            // labelStart_PEY
            // 
            labelStart_PEY.AutoSize = true;
            labelStart_PEY.Location = new Point(22, 60);
            labelStart_PEY.Name = "labelStart_PEY";
            labelStart_PEY.Size = new Size(85, 20);
            labelStart_PEY.TabIndex = 2;
            labelStart_PEY.Text = "Старт шага";
            // 
            // textBoxEnd
            // 
            textBoxEnd.Location = new Point(178, 91);
            textBoxEnd.Name = "textBoxEnd";
            textBoxEnd.Size = new Size(125, 27);
            textBoxEnd.TabIndex = 1;
            textBoxEnd.Text = "5";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(20, 91);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(125, 27);
            textBoxStart.TabIndex = 0;
            textBoxStart.Text = "-5";
            // 
            // groupBoxRes_PEY
            // 
            groupBoxRes_PEY.Controls.Add(labelRes_PEY);
            groupBoxRes_PEY.Controls.Add(textBoxRes);
            groupBoxRes_PEY.Location = new Point(454, 23);
            groupBoxRes_PEY.Name = "groupBoxRes_PEY";
            groupBoxRes_PEY.Size = new Size(329, 415);
            groupBoxRes_PEY.TabIndex = 2;
            groupBoxRes_PEY.TabStop = false;
            groupBoxRes_PEY.Text = "Вывод данных";
            // 
            // labelRes_PEY
            // 
            labelRes_PEY.AutoSize = true;
            labelRes_PEY.Location = new Point(16, 31);
            labelRes_PEY.Name = "labelRes_PEY";
            labelRes_PEY.Size = new Size(75, 20);
            labelRes_PEY.TabIndex = 1;
            labelRes_PEY.Text = "Результат";
            // 
            // textBoxRes
            // 
            textBoxRes.Location = new Point(16, 54);
            textBoxRes.Multiline = true;
            textBoxRes.Name = "textBoxRes";
            textBoxRes.Size = new Size(296, 331);
            textBoxRes.TabIndex = 0;
            // 
            // buttonHelp_PEY
            // 
            buttonHelp_PEY.BackColor = SystemColors.ActiveCaption;
            buttonHelp_PEY.Location = new Point(346, 304);
            buttonHelp_PEY.Name = "buttonHelp_PEY";
            buttonHelp_PEY.Size = new Size(74, 42);
            buttonHelp_PEY.TabIndex = 3;
            buttonHelp_PEY.Text = "???";
            buttonHelp_PEY.UseVisualStyleBackColor = false;
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.BackColor = SystemColors.MenuHighlight;
            buttonDone_PEY.Location = new Point(327, 352);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(113, 71);
            buttonDone_PEY.TabIndex = 4;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = false;
            buttonDone_PEY.Click += buttonDone_PEY_Click;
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
            Controls.Add(groupBoxTask_PEY);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 14 | Первухин Е.Ю.";
            groupBoxTask_PEY.ResumeLayout(false);
            groupBoxTask_PEY.PerformLayout();
            groupBoxVvod_PEY.ResumeLayout(false);
            groupBoxVvod_PEY.PerformLayout();
            groupBoxRes_PEY.ResumeLayout(false);
            groupBoxRes_PEY.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_PEY;
        private GroupBox groupBoxVvod_PEY;
        private GroupBox groupBoxRes_PEY;
        private TextBox textBox1;
        private Label labelEnd_PEY;
        private Label labelStart_PEY;
        private TextBox textBoxEnd;
        private TextBox textBoxStart;
        private Label labelRes_PEY;
        private TextBox textBoxRes;
        private Button buttonHelp_PEY;
        private Button buttonDone_PEY;
    }
}
