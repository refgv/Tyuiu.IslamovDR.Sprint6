namespace Tyuiu.IslamovDR.Sprint6.Task4.V14
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox groupBoxTask_IDR = null!;
        private Label labelCondition_IDR = null!;
        private GroupBox groupBoxInput_IDR = null!;
        private Label labelStart_IDR = null!;
        private TextBox textBoxStart_IDR = null!;
        private Label labelStop_IDR = null!;
        private TextBox textBoxStop_IDR = null!;
        private GroupBox groupBoxOutput_IDR = null!;
        private TextBox textBoxResult_IDR = null!;
        private GroupBox groupBoxChart_IDR = null!;
        private PictureBox pictureBoxChart_IDR = null!;
        private Button buttonDone_IDR = null!;
        private Button buttonSave_IDR = null!;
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
            labelStart_IDR = new Label();
            textBoxStart_IDR = new TextBox();
            labelStop_IDR = new Label();
            textBoxStop_IDR = new TextBox();
            groupBoxOutput_IDR = new GroupBox();
            textBoxResult_IDR = new TextBox();
            groupBoxChart_IDR = new GroupBox();
            pictureBoxChart_IDR = new PictureBox();
            buttonDone_IDR = new Button();
            buttonSave_IDR = new Button();
            buttonHelp_IDR = new Button();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxInput_IDR.SuspendLayout();
            groupBoxOutput_IDR.SuspendLayout();
            groupBoxChart_IDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_IDR).BeginInit();
            SuspendLayout();

            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Size = new Size(760, 75);
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 20);
            labelCondition_IDR.Text = "Табулировать функцию F(x) = 2x - 4 + (2x - 1) / (sin(x) + 1) на [-5; 5] с шагом 1.\r\nВывести в TextBox, построить график и сохранить в файл OutPutFileTask4V14.txt.";

            groupBoxInput_IDR.Controls.Add(textBoxStop_IDR);
            groupBoxInput_IDR.Controls.Add(labelStop_IDR);
            groupBoxInput_IDR.Controls.Add(textBoxStart_IDR);
            groupBoxInput_IDR.Controls.Add(labelStart_IDR);
            groupBoxInput_IDR.Location = new Point(12, 93);
            groupBoxInput_IDR.Size = new Size(210, 100);
            groupBoxInput_IDR.TabStop = false;
            groupBoxInput_IDR.Text = "Ввод данных";

            labelStart_IDR.AutoSize = true;
            labelStart_IDR.Location = new Point(12, 26);
            labelStart_IDR.Text = "Старт шага:";

            textBoxStart_IDR.Location = new Point(110, 23);
            textBoxStart_IDR.Size = new Size(80, 23);
            textBoxStart_IDR.Text = "-5";

            labelStop_IDR.AutoSize = true;
            labelStop_IDR.Location = new Point(12, 62);
            labelStop_IDR.Text = "Конец шага:";

            textBoxStop_IDR.Location = new Point(110, 59);
            textBoxStop_IDR.Size = new Size(80, 23);
            textBoxStop_IDR.Text = "5";

            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Location = new Point(232, 100);
            buttonDone_IDR.Size = new Size(170, 38);
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            buttonSave_IDR.BackColor = Color.LightYellow;
            buttonSave_IDR.Location = new Point(412, 100);
            buttonSave_IDR.Size = new Size(170, 38);
            buttonSave_IDR.Text = "Сохранить";
            buttonSave_IDR.UseVisualStyleBackColor = false;
            buttonSave_IDR.Click += buttonSave_IDR_Click;

            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(592, 100);
            buttonHelp_IDR.Size = new Size(180, 38);
            buttonHelp_IDR.Text = "Справка";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            groupBoxOutput_IDR.Controls.Add(textBoxResult_IDR);
            groupBoxOutput_IDR.Location = new Point(12, 200);
            groupBoxOutput_IDR.Size = new Size(210, 270);
            groupBoxOutput_IDR.TabStop = false;
            groupBoxOutput_IDR.Text = "Вывод данных";

            textBoxResult_IDR.Font = new Font("Consolas", 9F);
            textBoxResult_IDR.Location = new Point(10, 22);
            textBoxResult_IDR.Multiline = true;
            textBoxResult_IDR.ReadOnly = true;
            textBoxResult_IDR.ScrollBars = ScrollBars.Vertical;
            textBoxResult_IDR.Size = new Size(190, 236);

            groupBoxChart_IDR.Controls.Add(pictureBoxChart_IDR);
            groupBoxChart_IDR.Location = new Point(232, 148);
            groupBoxChart_IDR.Size = new Size(540, 322);
            groupBoxChart_IDR.TabStop = false;
            groupBoxChart_IDR.Text = "График функции";

            pictureBoxChart_IDR.BackColor = Color.White;
            pictureBoxChart_IDR.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChart_IDR.Location = new Point(10, 22);
            pictureBoxChart_IDR.Size = new Size(520, 288);
            pictureBoxChart_IDR.Paint += pictureBoxChart_IDR_Paint;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 482);
            Controls.Add(groupBoxChart_IDR);
            Controls.Add(groupBoxOutput_IDR);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonSave_IDR);
            Controls.Add(buttonDone_IDR);
            Controls.Add(groupBoxInput_IDR);
            Controls.Add(groupBoxTask_IDR);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Исламов Д. Р. | СМАРТб-26-1";

            groupBoxTask_IDR.ResumeLayout(false);
            groupBoxTask_IDR.PerformLayout();
            groupBoxInput_IDR.ResumeLayout(false);
            groupBoxInput_IDR.PerformLayout();
            groupBoxOutput_IDR.ResumeLayout(false);
            groupBoxOutput_IDR.PerformLayout();
            groupBoxChart_IDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_IDR).EndInit();
            ResumeLayout(false);
        }
    }
}
