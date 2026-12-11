namespace Tyuiu.IzingerVA.Sprint6.Task6.V27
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
            label1 = new Label();
            label2 = new Label();
            groupBoxInput_IVA = new GroupBox();
            groupBoxOutput_IVA = new GroupBox();
            textBoxInput_IVA = new TextBox();
            textBoxOutput_IVA = new TextBox();
            buttonOpenFile_IVA = new Button();
            buttonDone_IVA = new Button();
            buttonHelp_IVA = new Button();
            openFileDialogTask_IVA = new OpenFileDialog();
            groupBoxInput_IVA.SuspendLayout();
            groupBoxOutput_IVA.SuspendLayout();
            SuspendLayout();

            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Условие";

            label2.Location = new Point(12, 34);
            label2.Name = "label2";
            label2.Size = new Size(816, 67);
            label2.TabIndex = 1;
            label2.Text = "Дан файл InPutFileTask6V27.txt который может находится в любом месте на диске. Загрузить файл в textBoxIn через openFileDialog. Вывести слова в которых встречается H в результирующую строку и вывести ее в textBoxOut.";

            groupBoxInput_IVA.Controls.Add(textBoxInput_IVA);
            groupBoxInput_IVA.Location = new Point(12, 150);
            groupBoxInput_IVA.Name = "groupBoxInput_IVA";
            groupBoxInput_IVA.Size = new Size(390, 198);
            groupBoxInput_IVA.TabIndex = 2;
            groupBoxInput_IVA.TabStop = false;
            groupBoxInput_IVA.Text = "Входные данные";

            groupBoxOutput_IVA.Controls.Add(textBoxOutput_IVA);
            groupBoxOutput_IVA.Location = new Point(438, 150);
            groupBoxOutput_IVA.Name = "groupBoxOutput_IVA";
            groupBoxOutput_IVA.Size = new Size(390, 198);
            groupBoxOutput_IVA.TabIndex = 3;
            groupBoxOutput_IVA.TabStop = false;
            groupBoxOutput_IVA.Text = "Выходные данные";

            textBoxInput_IVA.Location = new Point(6, 37);
            textBoxInput_IVA.Multiline = true;
            textBoxInput_IVA.Name = "textBoxInput_IVA";
            textBoxInput_IVA.ReadOnly = true;
            textBoxInput_IVA.ScrollBars = ScrollBars.Vertical;
            textBoxInput_IVA.Size = new Size(378, 155);
            textBoxInput_IVA.TabIndex = 0;

            textBoxOutput_IVA.Location = new Point(6, 37);
            textBoxOutput_IVA.Multiline = true;
            textBoxOutput_IVA.Name = "textBoxOutput_IVA";
            textBoxOutput_IVA.ReadOnly = true;
            textBoxOutput_IVA.ScrollBars = ScrollBars.Vertical;
            textBoxOutput_IVA.Size = new Size(378, 155);
            textBoxOutput_IVA.TabIndex = 4;

            buttonOpenFile_IVA.Location = new Point(144, 104);
            buttonOpenFile_IVA.Name = "buttonOpenFile_IVA";
            buttonOpenFile_IVA.Size = new Size(126, 29);
            buttonOpenFile_IVA.TabIndex = 5;
            buttonOpenFile_IVA.Text = "Открыть файл";
            buttonOpenFile_IVA.UseVisualStyleBackColor = true;

            buttonDone_IVA.Location = new Point(12, 104);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(126, 29);
            buttonDone_IVA.TabIndex = 6;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(276, 104);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(126, 29);
            buttonHelp_IVA.TabIndex = 7;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            openFileDialogTask_IVA.DefaultExt = "txt";
            openFileDialogTask_IVA.FileName = "InPutFileTask6V27.txt";
            openFileDialogTask_IVA.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialogTask_IVA.Title = "Выберите файл";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 360);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(buttonOpenFile_IVA);
            Controls.Add(groupBoxOutput_IVA);
            Controls.Add(groupBoxInput_IVA);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormMain";
            Text = "Спринт 6 | Задание 6 | Вариант 27 | Изингер В. А. | РППб-26-1";
            groupBoxInput_IVA.ResumeLayout(false);
            groupBoxInput_IVA.PerformLayout();
            groupBoxOutput_IVA.ResumeLayout(false);
            groupBoxOutput_IVA.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
        private GroupBox groupBoxInput_IVA;
        private GroupBox groupBoxOutput_IVA;
        private TextBox textBoxInput_IVA;
        private TextBox textBoxOutput_IVA;
        private Button buttonOpenFile_IVA;
        private Button buttonDone_IVA;
        private Button buttonHelp_IVA;
        private OpenFileDialog openFileDialogTask_IVA;
    }
}
