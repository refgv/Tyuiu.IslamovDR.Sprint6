using Tyuiu.IslamovDR.Sprint6.Task2.V2.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task2.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_IDR_Click(object? sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_IDR.Text);
                int stopStep = Convert.ToInt32(textBoxStop_IDR.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                dataGridViewFunction_IDR.Rows.Clear();
                dataGridViewFunction_IDR.Columns.Clear();
                dataGridViewFunction_IDR.Columns.Add("X", "X");
                dataGridViewFunction_IDR.Columns.Add("FX", "F(X)");

                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewFunction_IDR.Rows.Add(Convert.ToString(startStep + i), Convert.ToString(valueArray[i]));
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
