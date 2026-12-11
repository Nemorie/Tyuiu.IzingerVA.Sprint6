namespace Tyuiu.IzingerVA.Sprint6.Task1.V19
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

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
            textBoxStartStep_IVA = new TextBox();
            textBoxResult_IVA = new TextBox();
            textBoxStopStep_IVA = new TextBox();
            buttonDone_IVA = new Button();
            buttonHelp_IVA = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();

            textBoxStartStep_IVA.Location = new Point(12, 267);
            textBoxStartStep_IVA.Name = "textBoxStartStep_IVA";
            textBoxStartStep_IVA.Size = new Size(125, 27);
            textBoxStartStep_IVA.TabIndex = 0;

            textBoxResult_IVA.Location = new Point(496, 78);
            textBoxResult_IVA.Multiline = true;
            textBoxResult_IVA.Name = "textBoxResult_IVA";
            textBoxResult_IVA.Size = new Size(292, 297);
            textBoxResult_IVA.TabIndex = 1;

            textBoxStopStep_IVA.Location = new Point(158, 267);
            textBoxStopStep_IVA.Name = "textBoxStopStep_IVA";
            textBoxStopStep_IVA.Size = new Size(125, 27);
            textBoxStopStep_IVA.TabIndex = 2;

            buttonDone_IVA.Location = new Point(689, 409);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(99, 29);
            buttonDone_IVA.TabIndex = 3;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(584, 409);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(99, 29);
            buttonHelp_IVA.TabIndex = 4;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            label1.AutoSize = true;
            label1.Location = new Point(15, 9);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 5;
            label1.Text = "Условие";

            label2.AutoSize = true;
            label2.Location = new Point(12, 215);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 6;
            label2.Text = "Ввод данных";

            label3.AutoSize = true;
            label3.Location = new Point(496, 9);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 7;
            label3.Text = "Вывод данных";

            label4.AutoSize = true;
            label4.Location = new Point(12, 244);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 8;
            label4.Text = "Старт шага";

            label5.AutoSize = true;
            label5.Location = new Point(158, 244);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 9;
            label5.Text = "Конец шага";

            label6.AutoSize = true;
            label6.Location = new Point(496, 42);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 10;
            label6.Text = "Результат";

            label7.Location = new Point(15, 42);
            label7.Name = "label7";
            label7.Size = new Size(433, 131);
            label7.TabIndex = 11;
            label7.Text = "Написать программу, которая выводит таблицу значений функции:\r\nF(x) = cos(x) + cos(x) / (x + 2) - 3x\r\n(произвести табулирование) f(x) на заданном диапазоне [-5; 5] с шагом 1.\r\nПроизвести проверку деления на ноль. При делении на ноль вернуть значение 0.\r\nРезультат вывести в TextBox. Значения округлить до двух знаков после запятой.";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(textBoxStopStep_IVA);
            Controls.Add(textBoxResult_IVA);
            Controls.Add(textBoxStartStep_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Task 1 | Вариант 19 | Изингер В. А. | РППб-26-1";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxStartStep_IVA;
        private TextBox textBoxResult_IVA;
        private TextBox textBoxStopStep_IVA;
        private Button buttonDone_IVA;
        private Button buttonHelp_IVA;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}
