using Tyuiu.PervuhinEY.Sprint6.Task0.V13.Lib;
namespace Tyuiu.PervuhinEY.Sprint6.Task0.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonDane_PEY_Click(object sender, EventArgs e)

        {
            DataService ds = new DataService();
            try
            {
                textBoxResalys_PEY.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarA_PEY.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBoxVarA_PEY_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBoxVarA_PEY_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxVarA_PEY_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Работу выполнил студент АСОиУБ-26-1 Первухин Е.Ю.", "Сообщение", MessageBoxButtons.OK);
        }
    }
}
