namespace Tyuiu.PervuhinEY.Sprint6.Task7.V10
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panel1 = new Panel();
            buttonHelp_PEY = new Button();
            buttonSave_PEY = new Button();
            buttonDone_PEY = new Button();
            buttonOpenFile_PEY = new Button();
            panel2 = new Panel();
            groupBoxTask_PEY = new GroupBox();
            textBoxTask_PEY = new TextBox();
            panel3 = new Panel();
            groupBoxVvod_PEY = new GroupBox();
            dataGridViewIn_PEY = new DataGridView();
            panel4 = new Panel();
            groupBoxRes_PEY = new GroupBox();
            dataGridViewOut_PEY = new DataGridView();
            openFileDialogTask_PEY = new OpenFileDialog();
            toolTipButton = new ToolTip(components);
            saveFileDialogMatrix_PEY = new SaveFileDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxTask_PEY.SuspendLayout();
            panel3.SuspendLayout();
            groupBoxVvod_PEY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_PEY).BeginInit();
            panel4.SuspendLayout();
            groupBoxRes_PEY.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_PEY).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonHelp_PEY);
            panel1.Controls.Add(buttonSave_PEY);
            panel1.Controls.Add(buttonDone_PEY);
            panel1.Controls.Add(buttonOpenFile_PEY);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 83);
            panel1.TabIndex = 0;
            // 
            // buttonHelp_PEY
            // 
            buttonHelp_PEY.Location = new Point(736, 12);
            buttonHelp_PEY.Name = "buttonHelp_PEY";
            buttonHelp_PEY.Size = new Size(52, 65);
            buttonHelp_PEY.TabIndex = 3;
            buttonHelp_PEY.Text = "Справка";
            buttonHelp_PEY.UseVisualStyleBackColor = true;
            buttonHelp_PEY.Click += buttonHelp_PEY_Click;
            // 
            // buttonSave_PEY
            // 
            buttonSave_PEY.Location = new Point(227, 12);
            buttonSave_PEY.Name = "buttonSave_PEY";
            buttonSave_PEY.Size = new Size(95, 65);
            buttonSave_PEY.TabIndex = 2;
            buttonSave_PEY.Text = "Сохранить";
            buttonSave_PEY.UseVisualStyleBackColor = true;
            buttonSave_PEY.Click += buttonSave_PEY_Click;
            // 
            // buttonDone_PEY
            // 
            buttonDone_PEY.Location = new Point(118, 12);
            buttonDone_PEY.Name = "buttonDone_PEY";
            buttonDone_PEY.Size = new Size(103, 65);
            buttonDone_PEY.TabIndex = 1;
            buttonDone_PEY.Text = "Выполнить";
            buttonDone_PEY.UseVisualStyleBackColor = true;
            buttonDone_PEY.Click += buttonDone_PEY_Click;
            // 
            // buttonOpenFile_PEY
            // 
            buttonOpenFile_PEY.Location = new Point(12, 12);
            buttonOpenFile_PEY.Name = "buttonOpenFile_PEY";
            buttonOpenFile_PEY.Size = new Size(90, 65);
            buttonOpenFile_PEY.TabIndex = 0;
            buttonOpenFile_PEY.Text = "Открыть файл";
            buttonOpenFile_PEY.UseVisualStyleBackColor = true;
            buttonOpenFile_PEY.Click += buttonOpenFile_PEY_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBoxTask_PEY);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 83);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 85);
            panel2.TabIndex = 1;
            // 
            // groupBoxTask_PEY
            // 
            groupBoxTask_PEY.Controls.Add(textBoxTask_PEY);
            groupBoxTask_PEY.Dock = DockStyle.Fill;
            groupBoxTask_PEY.Location = new Point(0, 0);
            groupBoxTask_PEY.Name = "groupBoxTask_PEY";
            groupBoxTask_PEY.Size = new Size(800, 85);
            groupBoxTask_PEY.TabIndex = 0;
            groupBoxTask_PEY.TabStop = false;
            groupBoxTask_PEY.Text = "Условие";
            // 
            // textBoxTask_PEY
            // 
            textBoxTask_PEY.Dock = DockStyle.Fill;
            textBoxTask_PEY.Location = new Point(3, 23);
            textBoxTask_PEY.Multiline = true;
            textBoxTask_PEY.Name = "textBoxTask_PEY";
            textBoxTask_PEY.Size = new Size(794, 59);
            textBoxTask_PEY.TabIndex = 0;
            textBoxTask_PEY.Text = resources.GetString("textBoxTask_PEY.Text");
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBoxVvod_PEY);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 168);
            panel3.Name = "panel3";
            panel3.Size = new Size(409, 282);
            panel3.TabIndex = 2;
            // 
            // groupBoxVvod_PEY
            // 
            groupBoxVvod_PEY.Controls.Add(dataGridViewIn_PEY);
            groupBoxVvod_PEY.Dock = DockStyle.Fill;
            groupBoxVvod_PEY.Location = new Point(0, 0);
            groupBoxVvod_PEY.Name = "groupBoxVvod_PEY";
            groupBoxVvod_PEY.Size = new Size(409, 282);
            groupBoxVvod_PEY.TabIndex = 0;
            groupBoxVvod_PEY.TabStop = false;
            groupBoxVvod_PEY.Text = "Ввод данных";
            // 
            // dataGridViewIn_PEY
            // 
            dataGridViewIn_PEY.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_PEY.ColumnHeadersVisible = false;
            dataGridViewIn_PEY.Dock = DockStyle.Fill;
            dataGridViewIn_PEY.Location = new Point(3, 23);
            dataGridViewIn_PEY.Name = "dataGridViewIn_PEY";
            dataGridViewIn_PEY.RowHeadersVisible = false;
            dataGridViewIn_PEY.RowHeadersWidth = 51;
            dataGridViewIn_PEY.Size = new Size(403, 256);
            dataGridViewIn_PEY.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(groupBoxRes_PEY);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(409, 168);
            panel4.Name = "panel4";
            panel4.Size = new Size(391, 282);
            panel4.TabIndex = 3;
            // 
            // groupBoxRes_PEY
            // 
            groupBoxRes_PEY.Controls.Add(dataGridViewOut_PEY);
            groupBoxRes_PEY.Dock = DockStyle.Fill;
            groupBoxRes_PEY.Location = new Point(0, 0);
            groupBoxRes_PEY.Name = "groupBoxRes_PEY";
            groupBoxRes_PEY.Size = new Size(391, 282);
            groupBoxRes_PEY.TabIndex = 0;
            groupBoxRes_PEY.TabStop = false;
            groupBoxRes_PEY.Text = "Вывод данных";
            // 
            // dataGridViewOut_PEY
            // 
            dataGridViewOut_PEY.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_PEY.ColumnHeadersVisible = false;
            dataGridViewOut_PEY.Dock = DockStyle.Fill;
            dataGridViewOut_PEY.Location = new Point(3, 23);
            dataGridViewOut_PEY.Name = "dataGridViewOut_PEY";
            dataGridViewOut_PEY.RowHeadersVisible = false;
            dataGridViewOut_PEY.RowHeadersWidth = 51;
            dataGridViewOut_PEY.Size = new Size(385, 256);
            dataGridViewOut_PEY.TabIndex = 0;
            // 
            // openFileDialogTask_PEY
            // 
            openFileDialogTask_PEY.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 10 | Первухин Е. Ю.";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBoxTask_PEY.ResumeLayout(false);
            groupBoxTask_PEY.PerformLayout();
            panel3.ResumeLayout(false);
            groupBoxVvod_PEY.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_PEY).EndInit();
            panel4.ResumeLayout(false);
            groupBoxRes_PEY.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_PEY).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonHelp_PEY;
        private Button buttonSave_PEY;
        private Button buttonDone_PEY;
        private Button buttonOpenFile_PEY;
        private Panel panel2;
        private GroupBox groupBoxTask_PEY;
        private Panel panel3;
        private GroupBox groupBoxVvod_PEY;
        private DataGridView dataGridViewIn_PEY;
        private Panel panel4;
        private GroupBox groupBoxRes_PEY;
        private DataGridView dataGridViewOut_PEY;
        private TextBox textBoxTask_PEY;
        private OpenFileDialog openFileDialogTask_PEY;
        private ToolTip toolTipButton;
        private SaveFileDialog saveFileDialogMatrix_PEY;
    }
}
