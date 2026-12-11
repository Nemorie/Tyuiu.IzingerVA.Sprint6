namespace Tyuiu.IzingerVA.Sprint6.Task3.V12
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
            dataGridViewMatrix_IVA = new DataGridView();
            buttonDone_IVA = new Button();
            buttonHelp_IVA = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_IVA).BeginInit();
            SuspendLayout();

            dataGridViewMatrix_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_IVA.Location = new Point(474, 57);
            dataGridViewMatrix_IVA.Name = "dataGridViewMatrix_IVA";
            dataGridViewMatrix_IVA.RowHeadersWidth = 51;
            dataGridViewMatrix_IVA.Size = new Size(300, 300);
            dataGridViewMatrix_IVA.TabIndex = 0;

            buttonDone_IVA.Location = new Point(669, 396);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(105, 29);
            buttonDone_IVA.TabIndex = 1;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(558, 396);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(105, 29);
            buttonHelp_IVA.TabIndex = 2;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            label1.AutoSize = true;
            label1.Location = new Point(26, 28);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 3;
            label1.Text = "Условие";

            label2.AutoSize = true;
            label2.Location = new Point(474, 28);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 4;
            label2.Text = "Результат";

            label3.Location = new Point(26, 57);
            label3.Name = "label3";
            label3.Size = new Size(317, 77);
            label3.TabIndex = 5;
            label3.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в первой строке на 0.";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(dataGridViewMatrix_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Task 3 | Вариант 12 | Изингер В. А. | РППб-26-1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_IVA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dataGridViewMatrix_IVA;
        private Button buttonDone_IVA;
        private Button buttonHelp_IVA;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
