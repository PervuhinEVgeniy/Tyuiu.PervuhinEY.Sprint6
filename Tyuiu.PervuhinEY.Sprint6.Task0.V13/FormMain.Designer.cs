namespace Tyuiu.PervuhinEY.Sprint6.Task0.V13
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
            fontDialog1 = new FontDialog();
            GroupBoxTask_PEY = new GroupBox();
            pictureBox1 = new PictureBox();
            textBoxTask_EYP = new TextBox();
            groupBoxReS_PEY = new GroupBox();
            labelY_PEY = new Label();
            textBoxResalys_PEY = new TextBox();
            groupBoxVVOD_PEY = new GroupBox();
            labelX_PEY = new Label();
            textBoxVarA_PEY = new TextBox();
            buttonDane_PEY = new Button();
            buttonHelp_PEY = new Button();
            GroupBoxTask_PEY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxReS_PEY.SuspendLayout();
            groupBoxVVOD_PEY.SuspendLayout();
            SuspendLayout();
            // 
            // GroupBoxTask_PEY
            // 
            GroupBoxTask_PEY.Controls.Add(pictureBox1);
            GroupBoxTask_PEY.Controls.Add(textBoxTask_EYP);
            GroupBoxTask_PEY.Location = new Point(12, 12);
            GroupBoxTask_PEY.Name = "GroupBoxTask_PEY";
            GroupBoxTask_PEY.Size = new Size(776, 244);
            GroupBoxTask_PEY.TabIndex = 0;
            GroupBoxTask_PEY.TabStop = false;
            GroupBoxTask_PEY.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(533, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 81);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // textBoxTask_EYP
            // 
            textBoxTask_EYP.Location = new Point(6, 28);
            textBoxTask_EYP.Multiline = true;
            textBoxTask_EYP.Name = "textBoxTask_EYP";
            textBoxTask_EYP.Size = new Size(494, 197);
            textBoxTask_EYP.TabIndex = 0;
            textBoxTask_EYP.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой. Графический интерфейс оформить по шаблону из лекции.";
            // 
            // groupBoxReS_PEY
            // 
            groupBoxReS_PEY.Controls.Add(labelY_PEY);
            groupBoxReS_PEY.Controls.Add(textBoxResalys_PEY);
            groupBoxReS_PEY.Location = new Point(588, 262);
            groupBoxReS_PEY.Name = "groupBoxReS_PEY";
            groupBoxReS_PEY.Size = new Size(200, 100);
            groupBoxReS_PEY.TabIndex = 1;
            groupBoxReS_PEY.TabStop = false;
            groupBoxReS_PEY.Text = "Ввывод данных";
            // 
            // labelY_PEY
            // 
            labelY_PEY.AutoSize = true;
            labelY_PEY.Location = new Point(42, 24);
            labelY_PEY.Name = "labelY_PEY";
            labelY_PEY.Size = new Size(60, 15);
            labelY_PEY.TabIndex = 1;
            labelY_PEY.Text = "Результат";
            // 
            // textBoxResalys_PEY
            // 
            textBoxResalys_PEY.Location = new Point(42, 42);
            textBoxResalys_PEY.Name = "textBoxResalys_PEY";
            textBoxResalys_PEY.ReadOnly = true;
            textBoxResalys_PEY.Size = new Size(100, 23);
            textBoxResalys_PEY.TabIndex = 0;
            // 
            // groupBoxVVOD_PEY
            // 
            groupBoxVVOD_PEY.Controls.Add(labelX_PEY);
            groupBoxVVOD_PEY.Controls.Add(textBoxVarA_PEY);
            groupBoxVVOD_PEY.Location = new Point(12, 262);
            groupBoxVVOD_PEY.Name = "groupBoxVVOD_PEY";
            groupBoxVVOD_PEY.Size = new Size(200, 100);
            groupBoxVVOD_PEY.TabIndex = 2;
            groupBoxVVOD_PEY.TabStop = false;
            groupBoxVVOD_PEY.Text = "Ввод данных ";
            // 
            // labelX_PEY
            // 
            labelX_PEY.AutoSize = true;
            labelX_PEY.Location = new Point(33, 24);
            labelX_PEY.Name = "labelX_PEY";
            labelX_PEY.Size = new Size(86, 15);
            labelX_PEY.TabIndex = 1;
            labelX_PEY.Text = "Переменная X";
            // 
            // textBoxVarA_PEY
            // 
            textBoxVarA_PEY.Location = new Point(33, 42);
            textBoxVarA_PEY.Name = "textBoxVarA_PEY";
            textBoxVarA_PEY.Size = new Size(100, 23);
            textBoxVarA_PEY.TabIndex = 0;
            textBoxVarA_PEY.TextChanged += textBoxVarA_PEY_TextChanged;
            textBoxVarA_PEY.KeyPress += textBoxVarA_PEY_KeyPress;
            // 
            // buttonDane_PEY
            // 
            buttonDane_PEY.Location = new Point(682, 394);
            buttonDane_PEY.Name = "buttonDane_PEY";
            buttonDane_PEY.Size = new Size(106, 44);
            buttonDane_PEY.TabIndex = 3;
            buttonDane_PEY.Text = "Выполнить ";
            buttonDane_PEY.UseVisualStyleBackColor = true;
            buttonDane_PEY.Click += buttonDane_PEY_Click;
            // 
            // buttonHelp_PEY
            // 
            buttonHelp_PEY.FlatStyle = FlatStyle.Flat;
            buttonHelp_PEY.Location = new Point(561, 394);
            buttonHelp_PEY.Name = "buttonHelp_PEY";
            buttonHelp_PEY.Size = new Size(94, 43);
            buttonHelp_PEY.TabIndex = 4;
            buttonHelp_PEY.Text = "?";
            buttonHelp_PEY.UseVisualStyleBackColor = true;
            buttonHelp_PEY.Click += textBoxVarA_PEY_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_PEY);
            Controls.Add(buttonDane_PEY);
            Controls.Add(groupBoxVVOD_PEY);
            Controls.Add(groupBoxReS_PEY);
            Controls.Add(GroupBoxTask_PEY);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 13 | Первухин Е.Ю.";
            GroupBoxTask_PEY.ResumeLayout(false);
            GroupBoxTask_PEY.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxReS_PEY.ResumeLayout(false);
            groupBoxReS_PEY.PerformLayout();
            groupBoxVVOD_PEY.ResumeLayout(false);
            groupBoxVVOD_PEY.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private FontDialog fontDialog1;
        private GroupBox GroupBoxTask_PEY;
        private GroupBox groupBoxReS_PEY;
        private GroupBox groupBoxVVOD_PEY;
        private TextBox textBoxTask_EYP;
        private TextBox textBoxResalys_PEY;
        private TextBox textBoxVarA_PEY;
        private Label labelY_PEY;
        private Label labelX_PEY;
        private PictureBox pictureBox1;
        private Button buttonDane_PEY;
        private Button buttonHelp_PEY;
    }
}
