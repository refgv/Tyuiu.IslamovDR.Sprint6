namespace Tyuiu.IslamovDR.Sprint6.Task3.V22
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox groupBoxTask_IDR = null!;
        private Label labelCondition_IDR = null!;
        private GroupBox groupBoxInput_IDR = null!;
        private DataGridView dataGridViewMatrixIn_IDR = null!;
        private GroupBox groupBoxOutput_IDR = null!;
        private DataGridView dataGridViewMatrixOut_IDR = null!;
        private Button buttonDone_IDR = null!;
        private Button buttonHelp_IDR = null!;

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
            groupBoxInput_IDR = new GroupBox();
            dataGridViewMatrixIn_IDR = new DataGridView();
            groupBoxOutput_IDR = new GroupBox();
            dataGridViewMatrixOut_IDR = new DataGridView();
            buttonDone_IDR = new Button();
            buttonHelp_IDR = new Button();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxInput_IDR.SuspendLayout();
            groupBoxOutput_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrixIn_IDR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrixOut_IDR).BeginInit();
            SuspendLayout();

            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Size = new Size(640, 70);
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 22);
            labelCondition_IDR.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в первой строке на 0.\r\nРезультат вывести в DataGridView.";

            groupBoxInput_IDR.Controls.Add(dataGridViewMatrixIn_IDR);
            groupBoxInput_IDR.Location = new Point(12, 88);
            groupBoxInput_IDR.Size = new Size(315, 220);
            groupBoxInput_IDR.TabStop = false;
            groupBoxInput_IDR.Text = "Исходный массив";

            dataGridViewMatrixIn_IDR.AllowUserToAddRows = false;
            dataGridViewMatrixIn_IDR.ColumnHeadersVisible = false;
            dataGridViewMatrixIn_IDR.Location = new Point(10, 22);
            dataGridViewMatrixIn_IDR.ReadOnly = true;
            dataGridViewMatrixIn_IDR.RowHeadersVisible = false;
            dataGridViewMatrixIn_IDR.Size = new Size(295, 185);

            groupBoxOutput_IDR.Controls.Add(dataGridViewMatrixOut_IDR);
            groupBoxOutput_IDR.Location = new Point(337, 88);
            groupBoxOutput_IDR.Size = new Size(315, 220);
            groupBoxOutput_IDR.TabStop = false;
            groupBoxOutput_IDR.Text = "Результат";

            dataGridViewMatrixOut_IDR.AllowUserToAddRows = false;
            dataGridViewMatrixOut_IDR.ColumnHeadersVisible = false;
            dataGridViewMatrixOut_IDR.Location = new Point(10, 22);
            dataGridViewMatrixOut_IDR.ReadOnly = true;
            dataGridViewMatrixOut_IDR.RowHeadersVisible = false;
            dataGridViewMatrixOut_IDR.Size = new Size(295, 185);

            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Location = new Point(337, 318);
            buttonDone_IDR.Size = new Size(190, 34);
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(537, 318);
            buttonHelp_IDR.Size = new Size(115, 34);
            buttonHelp_IDR.Text = "Справка";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 365);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonDone_IDR);
            Controls.Add(groupBoxOutput_IDR);
            Controls.Add(groupBoxInput_IDR);
            Controls.Add(groupBoxTask_IDR);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Исламов Д. Р. | СМАРТб-26-1";
            Load += FormMain_Load;

            groupBoxTask_IDR.ResumeLayout(false);
            groupBoxTask_IDR.PerformLayout();
            groupBoxInput_IDR.ResumeLayout(false);
            groupBoxOutput_IDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrixIn_IDR).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrixOut_IDR).EndInit();
            ResumeLayout(false);
        }
    }
}
