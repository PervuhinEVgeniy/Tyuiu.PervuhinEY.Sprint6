using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PervuhinEY.Sprint6.Task5.V5.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task5.V5
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string path = @"InPutDataFileTask5V5.txt";
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_PEY_Click(object sender, EventArgs e)
        {
            if (File.Exists(path))
            {
                System.Diagnostics.Process.Start("notepad.exe", path);
            }
            else
            {
                MessageBox.Show("Файл InPutDataFileTask5V5.txt не найден в папке bin/Debug!", "Ошибка");
            }
        }

        private void buttonDone_PEY_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл не найден в папке с программой!", "Ошибка");
                    return;
                }

                double[] valueArray = ds.LoadFromDataFile(path);

                dataGridViewResult_PEY.Rows.Clear();
                dataGridViewResult_PEY.Columns.Clear();
                dataGridViewResult_PEY.Columns.Add("Index", "№");
                dataGridViewResult_PEY.Columns.Add("Value", "Значение");

                chartResult_PEY.Legends.Clear();
                chartResult_PEY.Series[0].Points.Clear();
                chartResult_PEY.Series[0].ChartType = SeriesChartType.Column;

                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewResult_PEY.Rows.Add(i + 1, valueArray[i]);
                    chartResult_PEY.Series[0].Points.AddXY(i + 1, valueArray[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }

        private void buttonInfo_PEY_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание: вывести числа, кратные 2, и построить диаграмму.\nВыполнил: Первухин Е.Ю.", "Справка");
        }
    }
}
