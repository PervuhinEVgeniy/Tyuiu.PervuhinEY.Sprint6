using Tyuiu.PervuhinEY.Sprint6.Task2.V26.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task2.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonDone_PEY_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_PEY.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_PEY.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);



                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewTask_PEY.Rows.Add(new object[] { startStep, valueArray[i] });
                    startStep++;
                }



            }


            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}
