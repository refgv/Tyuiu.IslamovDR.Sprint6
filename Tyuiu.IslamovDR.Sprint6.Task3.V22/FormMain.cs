using Tyuiu.IslamovDR.Sprint6.Task3.V22.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task3.V22
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();

        private readonly int[,] matrix = new int[5, 5]
        {
            { 17,   0,  19,  -8,  -1 },
            {  9,   4,  -5,   7,  15 },
            { 11,  13,   4,  -4, -14 },
            { 11,  14,   5, -15,  16 },
            {  2, -14,  -2,  11,  11 }
        };

        public FormMain()
        {
            InitializeComponent();
        }

        private static void FillGrid(DataGridView grid, int[,] data)
        {
            int rows = data.GetUpperBound(0) + 1;
            int cols = data.Length / rows;
            grid.ColumnCount = cols;
            grid.RowCount = rows;
            for (int j = 0; j < cols; j++)
            {
                grid.Columns[j].Width = 50;
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = Convert.ToString(data[i, j]);
                }
            }
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            FillGrid(dataGridViewMatrixIn_IDR, matrix);
        }

        private void buttonDone_IDR_Click(object? sender, EventArgs e)
        {
            int[,] copy = (int[,])matrix.Clone();
            int[,] res = ds.Calculate(copy);
            FillGrid(dataGridViewMatrixOut_IDR, res);
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
