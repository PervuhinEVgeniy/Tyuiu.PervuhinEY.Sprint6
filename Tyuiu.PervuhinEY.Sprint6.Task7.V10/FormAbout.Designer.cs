namespace Tyuiu.PervuhinEY.Sprint6.Task7.V10
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            buttonOK_PEY = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(38, 34);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(520, 382);
            textBox1.TabIndex = 0;
            textBox1.Text = "Разработчик: Первухин Е.Ю.\r\nгруппа АСОиУб-26-1\r\n\r\nПрограмма разработана в рамках изучения языка C#\r\n\r\nТюменский индустриальный университет 2026\r\n\r\n";
            // 
            // buttonOK_PEY
            // 
            buttonOK_PEY.Location = new Point(639, 382);
            buttonOK_PEY.Name = "buttonOK_PEY";
            buttonOK_PEY.Size = new Size(94, 29);
            buttonOK_PEY.TabIndex = 1;
            buttonOK_PEY.Text = "ОК";
            buttonOK_PEY.UseVisualStyleBackColor = true;
            buttonOK_PEY.Click += buttonOK_PEY_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 253);
            Controls.Add(buttonOK_PEY);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimumSize = new Size(600, 300);
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button buttonOK_PEY;
    }
}