using Tyuiu.PervuhinEY.Sprint6.Task7.V10.Lib;

namespace Tyuiu.PervuhinEY.Sprint6.Task7.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        static int rows;
        static int columns;
        static string openFilePath;

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);

            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] line_i = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    arrayValues[i, j] = Convert.ToInt32(line_i[j]);
                }
            }
            return arrayValues;
        }
        private void buttonOpenFile_PEY_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_PEY.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_PEY.FileName;
                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_PEY.ColumnCount = columns;
                dataGridViewIn_PEY.RowCount = rows;
                dataGridViewOut_PEY.ColumnCount = columns;
                dataGridViewOut_PEY.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewIn_PEY.Columns[i].Width = 50;
                    dataGridViewOut_PEY.Columns[i].Width = 50;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewIn_PEY.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_PEY.Enabled = true;
            }
        }

        private void buttonDone_PEY_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(openFilePath))
            {
                return;
            }

            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut_PEY.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }
        }

        private void buttonSave_PEY_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_PEY.FileName = "OutPutFileTask7V28.cvs";
            saveFileDialogMatrix_PEY.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogMatrix_PEY.ShowDialog();

            string path = saveFileDialogMatrix_PEY.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExist = fileInfo.Exists;

            if (fileExist)
            {
                File.Delete(path);

            }
            int rows = dataGridViewOut_PEY.RowCount;
            int columns = dataGridViewOut_PEY.ColumnCount;

            string str = "";

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    if (c != columns - 1)
                    {
                        str = str + dataGridViewOut_PEY.Rows[r].Cells[c].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewOut_PEY.Rows[r].Cells[c].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }
        }

        private void buttonHelp_PEY_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}

