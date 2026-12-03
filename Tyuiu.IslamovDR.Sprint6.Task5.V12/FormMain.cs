using Tyuiu.IslamovDR.Sprint6.Task5.V12.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task5.V12
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private string currentPath = Path.Combine(@"C:\", "DataSprint6", "InPutFileTask5V12.txt");
        private double[]? currentValues;

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_IDR_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(currentPath))
                {
                    MessageBox.Show("Файл не найден: " + currentPath + "\nВыберите файл через кнопку \"Открыть файл\".", "Файл не найден", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double[] nums = ds.LoadFromDataFile(currentPath);
                currentValues = nums;

                dataGridViewNums_IDR.Rows.Clear();
                dataGridViewNums_IDR.Columns.Clear();
                dataGridViewNums_IDR.Columns.Add("Idx", "№");
                dataGridViewNums_IDR.Columns.Add("Val", "Значение");

                for (int i = 0; i < nums.Length; i++)
                {
                    dataGridViewNums_IDR.Rows.Add(Convert.ToString(i), Convert.ToString(nums[i]));
                }

                pictureBoxChart_IDR.Invalidate();
            }
            catch
            {
                MessageBox.Show("Ошибка при чтении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_IDR_Click(object? sender, EventArgs e)
        {
            if (openFileDialog_IDR.ShowDialog() == DialogResult.OK)
            {
                currentPath = openFileDialog_IDR.FileName;
                buttonDone_IDR_Click(sender, e);
            }
        }

        private void pictureBoxChart_IDR_Paint(object? sender, PaintEventArgs e)
        {
            if (currentValues == null || currentValues.Length == 0)
            {
                return;
            }

            Graphics g = e.Graphics;
            int pad = 30;
            int w = pictureBoxChart_IDR.Width - 2 * pad;
            int h = pictureBoxChart_IDR.Height - 2 * pad;

            double minY = Math.Min(0, currentValues.Min());
            double maxY = Math.Max(0, currentValues.Max());
            if (Math.Abs(maxY - minY) < 1e-6)
            {
                maxY = 1;
            }

            float zeroY = pad + h - (float)((0 - minY) / (maxY - minY) * h);
            using Pen axisPen = new Pen(Color.Black, 1);
            using Brush barBrush = new SolidBrush(Color.SteelBlue);
            g.DrawLine(axisPen, pad, zeroY, pad + w, zeroY);

            float slotW = (float)w / currentValues.Length;
            float barW = Math.Max(4, slotW * 0.7f);

            for (int i = 0; i < currentValues.Length; i++)
            {
                float x = pad + i * slotW + (slotW - barW) / 2f;
                float valY = pad + h - (float)((currentValues[i] - minY) / (maxY - minY) * h);
                float top = Math.Min(valY, zeroY);
                float barH = Math.Max(1, Math.Abs(valY - zeroY));
                g.FillRectangle(barBrush, x, top, barW, barH);
            }
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
