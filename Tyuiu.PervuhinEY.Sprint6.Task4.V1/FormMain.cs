using Tyuiu.PervuhinEY.Sprint6.Task4.V1.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task4.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();



        

        private void textBoxRes_PEY_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonHelp_PEY_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Таск  выполнил студент группы АСОиУб-26-1 Первухин Евгений", "Сообщение", MessageBoxButtons.OK);
        }

        private void buttonSave_PEY_Click_1(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4V1.txt";
                File.WriteAllText(path, textBoxRes_PEY.Text);

                DialogResult dialogResult = MessageBox.Show("Файл" + path + "сохранен успешно!\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }

            }

            catch
            {
                MessageBox.Show("Сбой при сохранении данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_PEY_Click_1(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_PEY.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_PEY.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_PEY.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_PEY.ChartAreas[0].AxisY.Title = "Ось Y";

                textBoxRes_PEY.Text = "";

                chartFunction_PEY.Series[0].Points.Clear();
                chartFunction_PEY.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                for (int i = 0; i < len; i++)
                {

                    this.chartFunction_PEY.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxRes_PEY.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}


