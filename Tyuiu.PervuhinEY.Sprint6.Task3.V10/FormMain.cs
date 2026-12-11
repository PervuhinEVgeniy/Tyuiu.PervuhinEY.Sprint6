using Tyuiu.PervuhinEY.Sprint6.Task3.V10.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task3.V10
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_PEY_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] matrix = {
                    { -17,   6, -19,   6, -13 },
                    { -19,   3,  12, -11,  19 },
                    { -20,  11,   9,  19, -19 },
                    { -20,  10,  -9,  17,   9 },
                    {  -4,   9,  -8,  13,  -8 }
                };

                int[,] resultMatrix = ds.Calculate(matrix);

                dataGridViewResult_PEY.Rows.Clear();
                dataGridViewResult_PEY.Columns.Clear();

                for (int j = 0; j < 5; j++)
                {
                    dataGridViewResult_PEY.Columns.Add("col" + j, "Столб " + j);
                }

                for (int i = 0; i < 5; i++)
                {
                    dataGridViewResult_PEY.Rows.Add();
                    for (int j = 0; j < 5; j++)
                    {
                        dataGridViewResult_PEY.Rows[i].Cells[j].Value = resultMatrix[i, j];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void buttonInfo_PEY_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: заменить четные значения в пятой строке на 0.\nВыполнил: Первухин Е.Ю.", "Справка");
        }
    }
}
