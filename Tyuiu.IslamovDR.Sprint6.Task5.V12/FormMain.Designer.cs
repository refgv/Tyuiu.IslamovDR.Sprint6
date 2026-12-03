namespace Tyuiu.IslamovDR.Sprint6.Task5.V12
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox groupBoxTask_IDR = null!;
        private Label labelCondition_IDR = null!;
        private GroupBox groupBoxOutput_IDR = null!;
        private DataGridView dataGridViewNums_IDR = null!;
        private GroupBox groupBoxChart_IDR = null!;
        private PictureBox pictureBoxChart_IDR = null!;
        private Button buttonDone_IDR = null!;
        private Button buttonOpenFile_IDR = null!;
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
            groupBoxOutput_IDR = new GroupBox();
            dataGridViewNums_IDR = new DataGridView();
            groupBoxChart_IDR = new GroupBox();
            pictureBoxChart_IDR = new PictureBox();
            buttonDone_IDR = new Button();
            buttonOpenFile_IDR = new Button();
            buttonHelp_IDR = new Button();
            openFileDialog_IDR = new OpenFileDialog();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxOutput_IDR.SuspendLayout();
            groupBoxChart_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_IDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_IDR).BeginInit();
            SuspendLayout();

            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Size = new Size(760, 75);
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 20);
            labelCondition_IDR.Text = "Прочитать данные из файла InPutFileTask5V12.txt. Вывести в DataGridView все числа,\r\nне кратные 5. Построить диаграмму по этим значениям. Округлить до трёх знаков.";

            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Location = new Point(12, 95);
            buttonDone_IDR.Size = new Size(200, 36);
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            buttonOpenFile_IDR.BackColor = Color.LightYellow;
            buttonOpenFile_IDR.Location = new Point(222, 95);
            buttonOpenFile_IDR.Size = new Size(200, 36);
            buttonOpenFile_IDR.Text = "Открыть файл";
            buttonOpenFile_IDR.UseVisualStyleBackColor = false;
            buttonOpenFile_IDR.Click += buttonOpenFile_IDR_Click;

            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(622, 95);
            buttonHelp_IDR.Size = new Size(150, 36);
            buttonHelp_IDR.Text = "Справка";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            groupBoxOutput_IDR.Controls.Add(dataGridViewNums_IDR);
            groupBoxOutput_IDR.Location = new Point(12, 140);
            groupBoxOutput_IDR.Size = new Size(240, 310);
            groupBoxOutput_IDR.TabStop = false;
            groupBoxOutput_IDR.Text = "Вывод данных";

            dataGridViewNums_IDR.AllowUserToAddRows = false;
            dataGridViewNums_IDR.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_IDR.Location = new Point(10, 22);
            dataGridViewNums_IDR.ReadOnly = true;
            dataGridViewNums_IDR.RowHeadersVisible = false;
            dataGridViewNums_IDR.Size = new Size(220, 276);

            groupBoxChart_IDR.Controls.Add(pictureBoxChart_IDR);
            groupBoxChart_IDR.Location = new Point(262, 140);
            groupBoxChart_IDR.Size = new Size(510, 310);
            groupBoxChart_IDR.TabStop = false;
            groupBoxChart_IDR.Text = "Диаграмма";

            pictureBoxChart_IDR.BackColor = Color.White;
            pictureBoxChart_IDR.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChart_IDR.Location = new Point(10, 22);
            pictureBoxChart_IDR.Size = new Size(490, 276);
            pictureBoxChart_IDR.Paint += pictureBoxChart_IDR_Paint;

            openFileDialog_IDR.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 464);
            Controls.Add(groupBoxChart_IDR);
            Controls.Add(groupBoxOutput_IDR);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonOpenFile_IDR);
            Controls.Add(buttonDone_IDR);
            Controls.Add(groupBoxTask_IDR);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Исламов Д. Р. | СМАРТб-26-1";

            groupBoxTask_IDR.ResumeLayout(false);
            groupBoxTask_IDR.PerformLayout();
            groupBoxOutput_IDR.ResumeLayout(false);
            groupBoxChart_IDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_IDR).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_IDR).EndInit();
            ResumeLayout(false);
        }
    }
}
