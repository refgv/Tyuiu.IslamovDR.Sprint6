using Tyuiu.IslamovDR.Sprint6.Task1.V3.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task1.V3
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

                textBoxResult_IDR.Text = "";
                textBoxResult_IDR.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_IDR.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_IDR.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    string strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", startStep + i, valueArray[i]);
                    textBoxResult_IDR.AppendText(strLine + Environment.NewLine);
                }

                textBoxResult_IDR.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
