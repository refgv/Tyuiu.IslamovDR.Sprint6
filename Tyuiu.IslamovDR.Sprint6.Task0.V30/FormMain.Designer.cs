namespace Tyuiu.IslamovDR.Sprint6.Task0.V30
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private GroupBox groupBoxTask_IDR = null!;
        private Label labelCondition_IDR = null!;
        private GroupBox groupBoxInput_IDR = null!;
        private Label labelVarX_IDR = null!;
        private TextBox textBoxVarX_IDR = null!;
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
            labelVarX_IDR = new Label();
            textBoxVarX_IDR = new TextBox();
            groupBoxOutput_IDR = new GroupBox();
            textBoxResult_IDR = new TextBox();
            buttonDone_IDR = new Button();
            buttonHelp_IDR = new Button();

            groupBoxTask_IDR.SuspendLayout();
            groupBoxInput_IDR.SuspendLayout();
            groupBoxOutput_IDR.SuspendLayout();
            SuspendLayout();

            // groupBoxTask_IDR
            groupBoxTask_IDR.Controls.Add(labelCondition_IDR);
            groupBoxTask_IDR.Location = new Point(12, 12);
            groupBoxTask_IDR.Name = "groupBoxTask_IDR";
            groupBoxTask_IDR.Size = new Size(460, 80);
            groupBoxTask_IDR.TabIndex = 0;
            groupBoxTask_IDR.TabStop = false;
            groupBoxTask_IDR.Text = "Условие";

            // labelCondition_IDR
            labelCondition_IDR.AutoSize = true;
            labelCondition_IDR.Location = new Point(10, 22);
            labelCondition_IDR.Name = "labelCondition_IDR";
            labelCondition_IDR.Size = new Size(420, 45);
            labelCondition_IDR.Text = "Дано выражение y(x) = x * sqrt(x + 3).\r\nВычислить значение при x = 3, результат вывести в TextBox.\r\nОкруглить до трёх знаков после запятой.";

            // groupBoxInput_IDR
            groupBoxInput_IDR.Controls.Add(textBoxVarX_IDR);
            groupBoxInput_IDR.Controls.Add(labelVarX_IDR);
            groupBoxInput_IDR.Location = new Point(12, 98);
            groupBoxInput_IDR.Name = "groupBoxInput_IDR";
            groupBoxInput_IDR.Size = new Size(220, 80);
            groupBoxInput_IDR.TabIndex = 1;
            groupBoxInput_IDR.TabStop = false;
            groupBoxInput_IDR.Text = "Ввод данных";

            // labelVarX_IDR
            labelVarX_IDR.AutoSize = true;
            labelVarX_IDR.Location = new Point(12, 32);
            labelVarX_IDR.Name = "labelVarX_IDR";
            labelVarX_IDR.Size = new Size(76, 15);
            labelVarX_IDR.Text = "Переменная X:";

            // textBoxVarX_IDR
            textBoxVarX_IDR.Location = new Point(98, 29);
            textBoxVarX_IDR.Name = "textBoxVarX_IDR";
            textBoxVarX_IDR.Size = new Size(100, 23);
            textBoxVarX_IDR.TabIndex = 0;
            textBoxVarX_IDR.Text = "3";
            textBoxVarX_IDR.KeyPress += textBoxVarX_IDR_KeyPress;

            // groupBoxOutput_IDR
            groupBoxOutput_IDR.Controls.Add(textBoxResult_IDR);
            groupBoxOutput_IDR.Location = new Point(252, 98);
            groupBoxOutput_IDR.Name = "groupBoxOutput_IDR";
            groupBoxOutput_IDR.Size = new Size(220, 80);
            groupBoxOutput_IDR.TabIndex = 2;
            groupBoxOutput_IDR.TabStop = false;
            groupBoxOutput_IDR.Text = "Вывод данных";

            // textBoxResult_IDR
            textBoxResult_IDR.Location = new Point(15, 29);
            textBoxResult_IDR.Name = "textBoxResult_IDR";
            textBoxResult_IDR.ReadOnly = true;
            textBoxResult_IDR.Size = new Size(190, 23);
            textBoxResult_IDR.TabIndex = 0;

            // buttonDone_IDR
            buttonDone_IDR.BackColor = Color.LightGreen;
            buttonDone_IDR.Location = new Point(252, 190);
            buttonDone_IDR.Name = "buttonDone_IDR";
            buttonDone_IDR.Size = new Size(140, 32);
            buttonDone_IDR.TabIndex = 3;
            buttonDone_IDR.Text = "Выполнить";
            buttonDone_IDR.UseVisualStyleBackColor = false;
            buttonDone_IDR.Click += buttonDone_IDR_Click;

            // buttonHelp_IDR
            buttonHelp_IDR.BackColor = Color.LightBlue;
            buttonHelp_IDR.Location = new Point(398, 190);
            buttonHelp_IDR.Name = "buttonHelp_IDR";
            buttonHelp_IDR.Size = new Size(74, 32);
            buttonHelp_IDR.TabIndex = 4;
            buttonHelp_IDR.Text = "?";
            buttonHelp_IDR.UseVisualStyleBackColor = false;
            buttonHelp_IDR.Click += buttonHelp_IDR_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 236);
            Controls.Add(buttonHelp_IDR);
            Controls.Add(buttonDone_IDR);
            Controls.Add(groupBoxOutput_IDR);
            Controls.Add(groupBoxInput_IDR);
            Controls.Add(groupBoxTask_IDR);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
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
