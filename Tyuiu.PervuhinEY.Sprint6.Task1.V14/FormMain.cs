using Tyuiu.PervuhinEY.Sprint6.Task1.V14.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task1.V14
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_PEY_Click(object sender, EventArgs e)
        { try
            {
                int startStep = Convert.ToInt32(textBoxStart.Text);
        int stopStep = Convert.ToInt32(textBoxEnd.Text);
        string strLine;
        int len = ds.GetMassFunction(startStep, stopStep).Length;
        double[] valueArray;
        valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxRes.Text = "";
                textBoxRes.AppendText("+-----------+-----------+" + Environment.NewLine);
                textBoxRes.AppendText("|   X       +  f(x)     |" + Environment.NewLine);
                textBoxRes.AppendText("+-----------+-----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|  {0,5:d}    |  {1,5:f2}    |", startStep, valueArray[i]);
                    textBoxRes.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

    textBoxRes.AppendText("+-----------+-----------+" + Environment.NewLine);
            
                }

                
            catch (Exception ex)
            {
    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
    }
}
