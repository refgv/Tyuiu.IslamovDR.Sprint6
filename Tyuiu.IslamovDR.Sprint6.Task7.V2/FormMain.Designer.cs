namespace Tyuiu.IslamovDR.Sprint6.Task7.V2
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox groupBoxTask_IDR = null!;
        private Label labelCondition_IDR = null!;
        private GroupBox groupBoxIn_IDR = null!;
        private DataGridView dataGridViewIn_IDR = null!;
        private GroupBox groupBoxOut_IDR = null!;
        private DataGridView dataGridViewOut_IDR = null!;
        private Button buttonOpenFile_IDR = null!;
        private Button buttonDone_IDR = null!;
        private Button buttonSaveFile_IDR = null!;
        private Button buttonHelp_IDR = null!;
        private OpenFileDialog openFileDialog_IDR = null!;
        private SaveFileDialog saveFileDialog_IDR = null!;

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
            dataGridViewIn_IDR = new DataGridView();
            groupBoxOut_IDR = new GroupBox();
            dataGridViewOut_IDR = new DataGridView();
            buttonOpenFile_IDR = new Button();
            buttonDone_IDR = new Button();
            buttonSaveFile_IDR = new Button();
            buttonHelp_IDR = new Button();
            openFileDialog_IDR = new OpenFileDialog();
            saveFileDialog_IDR = new SaveFileDialog();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxIn_IDR.SuspendLayout();
            groupBoxOut_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_IDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_IDR).BeginInit();
            SuspendLayout();

            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Size = new Size(760, 75);
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 20);
            labelCondition_IDR.Text = "Загрузить файл InPutFileTask7V2.csv в dataGridViewIn. Изменить во второй строке четные\r\nчисла на 555. Результат вывести в dataGridViewOut и сохранить в OutPutFileTask7.csv.";

            buttonOpenFile_IDR.BackColor = Color.LightYellow;
            buttonOpenFile_IDR.Location = new Point(12, 94);
            buttonOpenFile_IDR.Size = new Size(160, 36);
            buttonOpenFile_IDR.Text = "Открыть файл";
            buttonOpenFile_IDR.UseVisualStyleBackColor = false;
            buttonOpenFile_IDR.Click += buttonOpenFile_IDR_Click;

            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Enabled = false;
            buttonDone_IDR.Location = new Point(182, 94);
            buttonDone_IDR.Size = new Size(160, 36);
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            buttonSaveFile_IDR.BackColor = Color.LightCyan;
            buttonSaveFile_IDR.Enabled = false;
            buttonSaveFile_IDR.Location = new Point(352, 94);
            buttonSaveFile_IDR.Size = new Size(160, 36);
            buttonSaveFile_IDR.Text = "Сохранить файл";
            buttonSaveFile_IDR.UseVisualStyleBackColor = false;
            buttonSaveFile_IDR.Click += buttonSaveFile_IDR_Click;

            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(622, 94);
            buttonHelp_IDR.Size = new Size(150, 36);
            buttonHelp_IDR.Text = "Справка";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            groupBoxIn_IDR.Controls.Add(dataGridViewIn_IDR);
            groupBoxIn_IDR.Location = new Point(12, 140);
            groupBoxIn_IDR.Size = new Size(375, 290);
            groupBoxIn_IDR.TabStop = false;
            groupBoxIn_IDR.Text = "Ввод";

            dataGridViewIn_IDR.AllowUserToAddRows = false;
            dataGridViewIn_IDR.ColumnHeadersVisible = false;
            dataGridViewIn_IDR.Location = new Point(10, 22);
            dataGridViewIn_IDR.ReadOnly = true;
            dataGridViewIn_IDR.RowHeadersVisible = false;
            dataGridViewIn_IDR.Size = new Size(355, 256);

            groupBoxOut_IDR.Controls.Add(dataGridViewOut_IDR);
            groupBoxOut_IDR.Location = new Point(397, 140);
            groupBoxOut_IDR.Size = new Size(375, 290);
            groupBoxOut_IDR.TabStop = false;
            groupBoxOut_IDR.Text = "Вывод";

            dataGridViewOut_IDR.AllowUserToAddRows = false;
            dataGridViewOut_IDR.ColumnHeadersVisible = false;
            dataGridViewOut_IDR.Location = new Point(10, 22);
            dataGridViewOut_IDR.ReadOnly = true;
            dataGridViewOut_IDR.RowHeadersVisible = false;
            dataGridViewOut_IDR.Size = new Size(355, 256);

            openFileDialog_IDR.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog_IDR.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog_IDR.FileName = "OutPutFileTask7.csv";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 444);
            Controls.Add(groupBoxOut_IDR);
            Controls.Add(groupBoxIn_IDR);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonSaveFile_IDR);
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
            groupBoxOut_IDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_IDR).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_IDR).EndInit();
            ResumeLayout(false);
        }
    }
}
