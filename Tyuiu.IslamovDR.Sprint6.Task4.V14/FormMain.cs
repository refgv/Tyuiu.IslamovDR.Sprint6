using Tyuiu.IslamovDR.Sprint6.Task4.V14.Lib;

namespace Tyuiu.IslamovDR.Sprint6.Task4.V14
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private double[]? currentValues;
        private int currentStart;

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_IDR_Click(object? sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_IDR.Text);
                int stopStep = Convert.ToInt32(textBoxStop_IDR.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                currentValues = valueArray;
                currentStart = startStep;

                textBoxResult_IDR.Text = "";
                for (int i = 0; i < valueArray.Length; i++)
                {
                    textBoxResult_IDR.AppendText($"{startStep + i,4} | {valueArray[i],8:F2}{Environment.NewLine}");
                }

                pictureBoxChart_IDR.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxChart_IDR_Paint(object? sender, PaintEventArgs e)
        {
            if (currentValues == null || currentValues.Length < 2)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int pad = 35;
            int w = pictureBoxChart_IDR.Width - 2 * pad;
            int h = pictureBoxChart_IDR.Height - 2 * pad;

            double minY = currentValues.Min();
            double maxY = currentValues.Max();
            if (Math.Abs(maxY - minY) < 1e-6)
            {
                maxY += 1;
                minY -= 1;
            }

            using Pen axisPen = new Pen(Color.Gray, 1);
            using Pen linePen = new Pen(Color.Blue, 2);
            using Brush pointBrush = new SolidBrush(Color.Red);
            using Font font = new Font("Segoe UI", 8);

            g.DrawRectangle(axisPen, pad, pad, w, h);

            PointF[] pts = new PointF[currentValues.Length];
            for (int i = 0; i < currentValues.Length; i++)
            {
                float px = pad + (float)i / (currentValues.Length - 1) * w;
                float py = pad + h - (float)((currentValues[i] - minY) / (maxY - minY) * h);
                pts[i] = new PointF(px, py);
            }

            g.DrawLines(linePen, pts);
            foreach (PointF p in pts)
            {
                g.FillEllipse(pointBrush, p.X - 3, p.Y - 3, 6, 6);
            }

            g.DrawString($"X: [{currentStart}; {currentStart + currentValues.Length - 1}]", font, Brushes.Black, pad, 8);
            g.DrawString($"Y: [{minY:F2}; {maxY:F2}]", font, Brushes.Black, pad + 120, 8);
        }

        private void buttonSave_IDR_Click(object? sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V14.txt");
                File.WriteAllText(path, textBoxResult_IDR.Text);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + path + " сохранен успешно!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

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
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_IDR_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы СМАРТб-26-1 Исламов Даниил Радикович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
