namespace Tyuiu.IzingerVA.Sprint6.Task7.V11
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
            labelMain_IVA = new Label();
            dataGridViewIn_IVA = new DataGridView();
            dataGridViewOut_IVA = new DataGridView();
            buttonOpenFile_IVA = new Button();
            buttonDone_IVA = new Button();
            buttonSave_IVA = new Button();
            buttonHelp_IVA = new Button();
            groupBoxCondition_IVA = new GroupBox();
            groupBoxInput_IVA = new GroupBox();
            groupBoxOutput_IVA = new GroupBox();
            openFileDialogTask_IVA = new OpenFileDialog();
            saveFileDialogMatrix_IVA = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_IVA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_IVA).BeginInit();
            groupBoxCondition_IVA.SuspendLayout();
            groupBoxInput_IVA.SuspendLayout();
            groupBoxOutput_IVA.SuspendLayout();
            SuspendLayout();

            buttonOpenFile_IVA.Location = new Point(12, 20);
            buttonOpenFile_IVA.Name = "buttonOpenFile_IVA";
            buttonOpenFile_IVA.Size = new Size(135, 45);
            buttonOpenFile_IVA.TabIndex = 0;
            buttonOpenFile_IVA.Text = "Открыть файл";
            buttonOpenFile_IVA.UseVisualStyleBackColor = true;

            buttonDone_IVA.Location = new Point(159, 20);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(135, 45);
            buttonDone_IVA.TabIndex = 1;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonSave_IVA.Location = new Point(306, 20);
            buttonSave_IVA.Name = "buttonSave_IVA";
            buttonSave_IVA.Size = new Size(135, 45);
            buttonSave_IVA.TabIndex = 2;
            buttonSave_IVA.Text = "Сохранить";
            buttonSave_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(893, 20);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(135, 45);
            buttonHelp_IVA.TabIndex = 3;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            groupBoxCondition_IVA.Controls.Add(labelMain_IVA);
            groupBoxCondition_IVA.Location = new Point(12, 78);
            groupBoxCondition_IVA.Name = "groupBoxCondition_IVA";
            groupBoxCondition_IVA.Size = new Size(1016, 98);
            groupBoxCondition_IVA.TabIndex = 4;
            groupBoxCondition_IVA.TabStop = false;
            groupBoxCondition_IVA.Text = "Условие";

            labelMain_IVA.Location = new Point(10, 26);
            labelMain_IVA.Name = "labelMain_IVA";
            labelMain_IVA.Size = new Size(996, 62);
            labelMain_IVA.TabIndex = 0;
            labelMain_IVA.Text = "Дан файл InPutFileTask7V11.csv в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить в пятой строке отрицательные числа на 9. Результат вывести в объект dataGridViewOut. Сохранить результат в файл OutPutFileTask7.csv через saveFileDialog.";

            groupBoxInput_IVA.Controls.Add(dataGridViewIn_IVA);
            groupBoxInput_IVA.Location = new Point(12, 188);
            groupBoxInput_IVA.Name = "groupBoxInput_IVA";
            groupBoxInput_IVA.Size = new Size(500, 436);
            groupBoxInput_IVA.TabIndex = 5;
            groupBoxInput_IVA.TabStop = false;
            groupBoxInput_IVA.Text = "Ввод";

            dataGridViewIn_IVA.AllowUserToAddRows = false;
            dataGridViewIn_IVA.AllowUserToDeleteRows = false;
            dataGridViewIn_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_IVA.Location = new Point(10, 28);
            dataGridViewIn_IVA.Name = "dataGridViewIn_IVA";
            dataGridViewIn_IVA.ReadOnly = true;
            dataGridViewIn_IVA.RowHeadersVisible = false;
            dataGridViewIn_IVA.RowHeadersWidth = 51;
            dataGridViewIn_IVA.Size = new Size(480, 396);
            dataGridViewIn_IVA.TabIndex = 0;

            groupBoxOutput_IVA.Controls.Add(dataGridViewOut_IVA);
            groupBoxOutput_IVA.Location = new Point(528, 188);
            groupBoxOutput_IVA.Name = "groupBoxOutput_IVA";
            groupBoxOutput_IVA.Size = new Size(500, 436);
            groupBoxOutput_IVA.TabIndex = 6;
            groupBoxOutput_IVA.TabStop = false;
            groupBoxOutput_IVA.Text = "Вывод";

            dataGridViewOut_IVA.AllowUserToAddRows = false;
            dataGridViewOut_IVA.AllowUserToDeleteRows = false;
            dataGridViewOut_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_IVA.Location = new Point(10, 28);
            dataGridViewOut_IVA.Name = "dataGridViewOut_IVA";
            dataGridViewOut_IVA.ReadOnly = true;
            dataGridViewOut_IVA.RowHeadersVisible = false;
            dataGridViewOut_IVA.RowHeadersWidth = 51;
            dataGridViewOut_IVA.Size = new Size(480, 396);
            dataGridViewOut_IVA.TabIndex = 0;

            openFileDialogTask_IVA.FileName = "InPutFileTask7V11.csv";
            openFileDialogTask_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogTask_IVA.Title = "Выберите исходный CSV-файл";

            saveFileDialogMatrix_IVA.DefaultExt = "csv";
            saveFileDialogMatrix_IVA.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_IVA.Title = "Сохранить результат";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 636);
            Controls.Add(groupBoxOutput_IVA);
            Controls.Add(groupBoxInput_IVA);
            Controls.Add(groupBoxCondition_IVA);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonSave_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(buttonOpenFile_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Задание 7 | Вариант 11 | Изингер В. А. | РППб-26-1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_IVA).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_IVA).EndInit();
            groupBoxCondition_IVA.ResumeLayout(false);
            groupBoxInput_IVA.ResumeLayout(false);
            groupBoxOutput_IVA.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelMain_IVA;
        private DataGridView dataGridViewIn_IVA;
        private DataGridView dataGridViewOut_IVA;
        private Button buttonOpenFile_IVA;
        private Button buttonDone_IVA;
        private Button buttonSave_IVA;
        private Button buttonHelp_IVA;
        private GroupBox groupBoxCondition_IVA;
        private GroupBox groupBoxInput_IVA;
        private GroupBox groupBoxOutput_IVA;
        private OpenFileDialog openFileDialogTask_IVA;
        private SaveFileDialog saveFileDialogMatrix_IVA;
    }
}
