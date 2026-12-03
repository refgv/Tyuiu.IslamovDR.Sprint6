using Tyuiu.IslamovDR.Sprint6.Task7.V2.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task7.V2
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private string openFilePath = string.Empty;
        private int[,]? outMatrix;

        public FormMain()
        {
            InitializeComponent();
        }

        private static int[,] LoadFromCsv(string path)
        {
            string[] lines = File.ReadAllLines(path).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
            int rows = lines.Length;
            int cols = lines[0].Split(';', StringSplitOptions.RemoveEmptyEntries).Length;
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';', StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(parts[j].Trim());
                }
            }

            return matrix;
        }

        private static void FillGrid(DataGridView grid, int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int cols = matrix.Length / rows;
            grid.ColumnCount = cols;
            grid.RowCount = rows;

            for (int j = 0; j < cols; j++)
            {
                grid.Columns[j].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonOpenFile_IDR_Click(object? sender, EventArgs e)
        {
            if (openFileDialog_IDR.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialog_IDR.FileName;
                int[,] inputMatrix = LoadFromCsv(openFilePath);
                FillGrid(dataGridViewIn_IDR, inputMatrix);
                buttonDone_IDR.Enabled = true;
            }
        }

        private void buttonDone_IDR_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePath) && File.Exists(openFilePath))
            {
                outMatrix = ds.GetMatrix(openFilePath);
                FillGrid(dataGridViewOut_IDR, outMatrix);
                buttonSaveFile_IDR.Enabled = true;
            }
        }

        private void buttonSaveFile_IDR_Click(object? sender, EventArgs e)
        {
            if (outMatrix == null)
            {
                return;
            }

            saveFileDialog_IDR.FileName = "OutPutFileTask7.csv";
            saveFileDialog_IDR.InitialDirectory = Path.GetTempPath();
            if (saveFileDialog_IDR.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog_IDR.FileName;
                int rows = outMatrix.GetUpperBound(0) + 1;
                int cols = outMatrix.Length / rows;

                List<string> lines = new List<string>();
                for (int i = 0; i < rows; i++)
                {
                    string[] rowVals = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        rowVals[j] = Convert.ToString(outMatrix[i, j]);
                    }
                    lines.Add(string.Join(";", rowVals));
                }

                File.WriteAllLines(path, lines);
            }
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
