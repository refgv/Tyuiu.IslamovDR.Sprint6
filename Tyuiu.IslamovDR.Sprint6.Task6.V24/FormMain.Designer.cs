namespace Tyuiu.IslamovDR.Sprint6.Task6.V24
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox groupBoxTask_IDR = null!;
        private Label labelCondition_IDR = null!;
        private GroupBox groupBoxIn_IDR = null!;
        private TextBox textBoxIn_IDR = null!;
        private GroupBox groupBoxOut_IDR = null!;
        private TextBox textBoxOut_IDR = null!;
        private Button buttonOpenFile_IDR = null!;
        private Button buttonDone_IDR = null!;
        private Button buttonHelp_IDR = null!;
        private OpenFileDialog openFileDialog_IDR = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxTask_IDR = new GroupBox();
            labelCondition_IDR = new Label();
            groupBoxIn_IDR = new GroupBox();
            textBoxIn_IDR = new TextBox();
            groupBoxOut_IDR = new GroupBox();
            textBoxOut_IDR = new TextBox();
            buttonOpenFile_IDR = new Button();
            buttonDone_IDR = new Button();
            buttonHelp_IDR = new Button();
            openFileDialog_IDR = new OpenFileDialog();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxIn_IDR.SuspendLayout();
            groupBoxOut_IDR.SuspendLayout();
            SuspendLayout();

            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Size = new Size(700, 70);
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 22);
            labelCondition_IDR.Text = "Загрузить файл InPutFileTask6V24.txt через OpenFileDialog в textBoxIn.\r\nВывести первое слово каждой строки в результирующую строку в textBoxOut.";

            buttonOpenFile_IDR.BackColor = Color.LightYellow;
            buttonOpenFile_IDR.Location = new Point(12, 90);
            buttonOpenFile_IDR.Size = new Size(180, 34);
            buttonOpenFile_IDR.Text = "Открыть файл";
            buttonOpenFile_IDR.UseVisualStyleBackColor = false;
            buttonOpenFile_IDR.Click += buttonOpenFile_IDR_Click;

            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Enabled = false;
            buttonDone_IDR.Location = new Point(202, 90);
            buttonDone_IDR.Size = new Size(180, 34);
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(562, 90);
            buttonHelp_IDR.Size = new Size(150, 34);
            buttonHelp_IDR.Text = "Справка";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            groupBoxIn_IDR.Controls.Add(textBoxIn_IDR);
            groupBoxIn_IDR.Location = new Point(12, 132);
            groupBoxIn_IDR.Size = new Size(345, 250);
            groupBoxIn_IDR.TabStop = false;
            groupBoxIn_IDR.Text = "Ввод";

            textBoxIn_IDR.Location = new Point(10, 22);
            textBoxIn_IDR.Multiline = true;
            textBoxIn_IDR.ReadOnly = true;
            textBoxIn_IDR.ScrollBars = ScrollBars.Both;
            textBoxIn_IDR.Size = new Size(325, 216);

            groupBoxOut_IDR.Controls.Add(textBoxOut_IDR);
            groupBoxOut_IDR.Location = new Point(367, 132);
            groupBoxOut_IDR.Size = new Size(345, 250);
            groupBoxOut_IDR.TabStop = false;
            groupBoxOut_IDR.Text = "Вывод";

            textBoxOut_IDR.Location = new Point(10, 22);
            textBoxOut_IDR.Multiline = true;
            textBoxOut_IDR.ReadOnly = true;
            textBoxOut_IDR.ScrollBars = ScrollBars.Both;
            textBoxOut_IDR.Size = new Size(325, 216);

            openFileDialog_IDR.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 396);
            Controls.Add(groupBoxOut_IDR);
            Controls.Add(groupBoxIn_IDR);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonDone_IDR);
            Controls.Add(buttonOpenFile_IDR);
            Controls.Add(groupBoxTask_IDR);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Исламов Д. Р. | СМАРТб-26-1";

            groupBoxTask_IDR.ResumeLayout(false);
            groupBoxTask_IDR.PerformLayout();
            groupBoxIn_IDR.ResumeLayout(false);
            groupBoxIn_IDR.PerformLayout();
            groupBoxOut_IDR.ResumeLayout(false);
            groupBoxOut_IDR.PerformLayout();
            ResumeLayout(false);
        }
    }
}
