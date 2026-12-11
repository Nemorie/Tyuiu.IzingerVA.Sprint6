namespace Tyuiu.IzingerVA.Sprint6.Task0.V16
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
            textBoxVarX_IVA = new TextBox();
            textBoxResult_IVA = new TextBox();
            buttonDone_IVA = new Button();
            buttonHelp_IVA = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();

            textBoxVarX_IVA.Location = new Point(426, 351);
            textBoxVarX_IVA.Name = "textBoxVarX_IVA";
            textBoxVarX_IVA.Size = new Size(125, 27);
            textBoxVarX_IVA.TabIndex = 0;

            textBoxResult_IVA.Location = new Point(663, 355);
            textBoxResult_IVA.Name = "textBoxResult_IVA";
            textBoxResult_IVA.Size = new Size(125, 27);
            textBoxResult_IVA.TabIndex = 1;

            buttonDone_IVA.Location = new Point(676, 409);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(112, 29);
            buttonDone_IVA.TabIndex = 2;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(637, 409);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(33, 29);
            buttonHelp_IVA.TabIndex = 3;
            buttonHelp_IVA.Text = "?";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 4;
            label1.Text = "Условие";

            label2.AutoSize = true;
            label2.Location = new Point(12, 51);
            label2.Name = "label2";
            label2.Size = new Size(597, 20);
            label2.TabIndex = 5;
            label2.Text = "Вычислить значение выражения при x = 3. Округлить до трёх знаков после запятой";

            label3.AutoSize = true;
            label3.Location = new Point(306, 358);
            label3.Name = "label3";
            label3.Size = new Size(114, 20);
            label3.TabIndex = 6;
            label3.Text = "Переменная X:";

            label4.AutoSize = true;
            label4.Location = new Point(579, 358);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 7;
            label4.Text = "Результат:";

            pictureBox1.Image = Properties.Resources.Formula;
            pictureBox1.Location = new Point(619, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 62);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;

            label5.AutoSize = true;
            label5.Location = new Point(426, 328);
            label5.Name = "label5";
            label5.Size = new Size(102, 20);
            label5.TabIndex = 9;
            label5.Text = "Ввод данных:";

            label6.AutoSize = true;
            label6.Location = new Point(663, 328);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 10;
            label6.Text = "Вывод данных:";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(textBoxResult_IVA);
            Controls.Add(textBoxVarX_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Task 0 | Вариант 16 | Изингер В. А. | РППб-26-1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxVarX_IVA;
        private TextBox textBoxResult_IVA;
        private Button buttonDone_IVA;
        private Button buttonHelp_IVA;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private Label label5;
        private Label label6;
    }
}
