using Tyuiu.IslamovDR.Sprint6.Task6.V24.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task6.V24
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private string openFilePath = string.Empty;

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_IDR_Click(object? sender, EventArgs e)
        {
            if (openFileDialog_IDR.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialog_IDR.FileName;
                textBoxIn_IDR.Text = File.ReadAllText(openFilePath);
                buttonDone_IDR.Enabled = true;
            }
        }

        private void buttonDone_IDR_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePath) && File.Exists(openFilePath))
            {
                textBoxOut_IDR.Text = ds.CollectTextFromFile(openFilePath);
            }
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
