namespace Tyuiu.IslamovDR.Sprint6.Task1.V3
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
            labelStart_IDR = new Label();
            textBoxStart_IDR = new TextBox();
            labelStop_IDR = new Label();
            textBoxStop_IDR = new TextBox();
            groupBoxOutput_IDR = new GroupBox();
            textBoxResult_IDR = new TextBox();
            buttonDone_IDR = new Button();
            buttonHelp_IDR = new Button();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxInput_IDR.SuspendLayout();
            groupBoxOutput_IDR.SuspendLayout();
            SuspendLayout();

            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Size = new Size(520, 85);
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 20);
            labelCondition_IDR.Text = "Табулировать функцию F(x) = 5 - 3x + (1 + sin(x)) / (2x - 0.5)\r\nна диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0.\r\nОкруглить до двух знаков после запятой и вывести в TextBox.";

            groupBoxInput_IDR.Controls.Add(textBoxStop_IDR);
            groupBoxInput_IDR.Controls.Add(labelStop_IDR);
            groupBoxInput_IDR.Controls.Add(textBoxStart_IDR);
            groupBoxInput_IDR.Controls.Add(labelStart_IDR);
            groupBoxInput_IDR.Location = new Point(12, 103);
            groupBoxInput_IDR.Size = new Size(200, 120);
            groupBoxInput_IDR.TabStop = false;
            groupBoxInput_IDR.Text = "Ввод данных";

            labelStart_IDR.AutoSize = true;
            labelStart_IDR.Location = new Point(12, 28);
            labelStart_IDR.Text = "Старт шага:";

            textBoxStart_IDR.Location = new Point(110, 25);
            textBoxStart_IDR.Size = new Size(70, 23);
            textBoxStart_IDR.Text = "-5";

            labelStop_IDR.AutoSize = true;
            labelStop_IDR.Location = new Point(12, 68);
            labelStop_IDR.Text = "Конец шага:";

            textBoxStop_IDR.Location = new Point(110, 65);
            textBoxStop_IDR.Size = new Size(70, 23);
            textBoxStop_IDR.Text = "5";

            groupBoxOutput_IDR.Controls.Add(textBoxResult_IDR);
            groupBoxOutput_IDR.Location = new Point(222, 103);
            groupBoxOutput_IDR.Size = new Size(310, 250);
            groupBoxOutput_IDR.TabStop = false;
            groupBoxOutput_IDR.Text = "Вывод данных";

            textBoxResult_IDR.Font = new Font("Consolas", 9.5F);
            textBoxResult_IDR.Location = new Point(10, 22);
            textBoxResult_IDR.Multiline = true;
            textBoxResult_IDR.ReadOnly = true;
            textBoxResult_IDR.ScrollBars = ScrollBars.Vertical;
            textBoxResult_IDR.Size = new Size(290, 218);

            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Location = new Point(12, 235);
            buttonDone_IDR.Size = new Size(200, 36);
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(12, 280);
            buttonHelp_IDR.Size = new Size(200, 36);
            buttonHelp_IDR.Text = "Справка";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 365);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonDone_IDR);
            Controls.Add(groupBoxOutput_IDR);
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
            ResumeLayout(false);
        }
    }
}
