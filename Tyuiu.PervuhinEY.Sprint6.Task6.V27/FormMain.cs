using Tyuiu.PervuhinEY.Sprint6.Task6.V27.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task6.V27
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string path = "";
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonLoadFile_PEY_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialog1.FileName;
                try { textBoxIn_PEY.Text = File.ReadAllText(path); }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void buttonDone_PEY_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Сначала загрузите файл!", "Ошибка");
                return;
            }
            try { textBoxOut_PEY.Text = ds.CollectTextFromFile(path); }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void buttonInfo_PEY_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: загрузить файл и вывести слова с буквой H.\nВыполнил: Первухин Е.Ю.", "Справка");
        }
    }
}
