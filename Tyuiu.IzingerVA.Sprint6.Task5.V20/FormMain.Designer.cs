namespace Tyuiu.IzingerVA.Sprint6.Task5.V20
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            labelCondition_IVA = new Label();
            labelConditionText_IVA = new Label();
            labelOutput_IVA = new Label();
            dataGridViewData_IVA = new DataGridView();
            chartFunction_IVA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_IVA = new Button();
            buttonOpenFile_IVA = new Button();
            buttonHelp_IVA = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData_IVA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_IVA).BeginInit();
            SuspendLayout();

            labelCondition_IVA.AutoSize = true;
            labelCondition_IVA.Location = new Point(26, 20);
            labelCondition_IVA.Name = "labelCondition_IVA";
            labelCondition_IVA.Size = new Size(67, 20);
            labelCondition_IVA.TabIndex = 0;
            labelCondition_IVA.Text = "Условие";

            labelConditionText_IVA.Location = new Point(26, 53);
            labelConditionText_IVA.Name = "labelConditionText_IVA";
            labelConditionText_IVA.Size = new Size(307, 150);
            labelConditionText_IVA.TabIndex = 1;
            labelConditionText_IVA.Text = "Прочитать данные из файла InPutFileTask5V20.txt. Вывести в DataGridView все числа, кратные 2. Построить диаграмму по этим значениям. У вещественных значений округлить до трёх знаков после запятой.";

            labelOutput_IVA.AutoSize = true;
            labelOutput_IVA.Location = new Point(457, 20);
            labelOutput_IVA.Name = "labelOutput_IVA";
            labelOutput_IVA.Size = new Size(110, 20);
            labelOutput_IVA.TabIndex = 2;
            labelOutput_IVA.Text = "Вывод данных";

            dataGridViewData_IVA.AllowUserToAddRows = false;
            dataGridViewData_IVA.AllowUserToDeleteRows = false;
            dataGridViewData_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewData_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData_IVA.Location = new Point(457, 53);
            dataGridViewData_IVA.Name = "dataGridViewData_IVA";
            dataGridViewData_IVA.ReadOnly = true;
            dataGridViewData_IVA.RowHeadersWidth = 51;
            dataGridViewData_IVA.Size = new Size(238, 184);
            dataGridViewData_IVA.TabIndex = 3;

            chartArea1.Name = "ChartArea1";
            chartFunction_IVA.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_IVA.Legends.Add(legend1);
            chartFunction_IVA.Location = new Point(457, 254);
            chartFunction_IVA.Name = "chartFunction_IVA";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_IVA.Series.Add(series1);
            chartFunction_IVA.Size = new Size(238, 184);
            chartFunction_IVA.TabIndex = 4;
            chartFunction_IVA.Text = "chart1";

            buttonDone_IVA.Location = new Point(296, 409);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(129, 29);
            buttonDone_IVA.TabIndex = 5;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonOpenFile_IVA.Location = new Point(161, 409);
            buttonOpenFile_IVA.Name = "buttonOpenFile_IVA";
            buttonOpenFile_IVA.Size = new Size(129, 29);
            buttonOpenFile_IVA.TabIndex = 6;
            buttonOpenFile_IVA.Text = "Открыть файл";
            buttonOpenFile_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(26, 409);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(129, 29);
            buttonHelp_IVA.TabIndex = 7;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(726, 450);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonOpenFile_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(chartFunction_IVA);
            Controls.Add(dataGridViewData_IVA);
            Controls.Add(labelOutput_IVA);
            Controls.Add(labelConditionText_IVA);
            Controls.Add(labelCondition_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Задание 5 | Вариант 20 | Изингер В. А. | РППб-26-1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewData_IVA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_IVA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelCondition_IVA;
        private Label labelConditionText_IVA;
        private Label labelOutput_IVA;
        private DataGridView dataGridViewData_IVA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_IVA;
        private Button buttonDone_IVA;
        private Button buttonOpenFile_IVA;
        private Button buttonHelp_IVA;
    }
}
