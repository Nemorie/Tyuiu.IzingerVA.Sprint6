namespace Tyuiu.IzingerVA.Sprint6.Task2.V25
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            textBoxStartStep_IVA = new TextBox();
            textBoxStopStep_IVA = new TextBox();
            dataGridViewFunction_IVA = new DataGridView();
            columnX_IVA = new DataGridViewTextBoxColumn();
            columnFx_IVA = new DataGridViewTextBoxColumn();
            buttonDone_IVA = new Button();
            buttonHelp_IVA = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            chartFunction_IVA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_IVA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_IVA).BeginInit();
            SuspendLayout();

            textBoxStartStep_IVA.Location = new Point(28, 284);
            textBoxStartStep_IVA.Name = "textBoxStartStep_IVA";
            textBoxStartStep_IVA.Size = new Size(125, 27);
            textBoxStartStep_IVA.TabIndex = 0;

            textBoxStopStep_IVA.Location = new Point(28, 364);
            textBoxStopStep_IVA.Name = "textBoxStopStep_IVA";
            textBoxStopStep_IVA.Size = new Size(125, 27);
            textBoxStopStep_IVA.TabIndex = 1;

            dataGridViewFunction_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_IVA.Columns.AddRange(new DataGridViewColumn[] { columnX_IVA, columnFx_IVA });
            dataGridViewFunction_IVA.Location = new Point(470, 55);
            dataGridViewFunction_IVA.Name = "dataGridViewFunction_IVA";
            dataGridViewFunction_IVA.RowHeadersWidth = 51;
            dataGridViewFunction_IVA.Size = new Size(300, 371);
            dataGridViewFunction_IVA.TabIndex = 2;

            columnX_IVA.HeaderText = "X";
            columnX_IVA.MinimumWidth = 6;
            columnX_IVA.Name = "columnX_IVA";
            columnX_IVA.Width = 125;

            columnFx_IVA.HeaderText = "F(X)";
            columnFx_IVA.MinimumWidth = 6;
            columnFx_IVA.Name = "columnFx_IVA";
            columnFx_IVA.Width = 125;

            buttonDone_IVA.Location = new Point(329, 397);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(104, 29);
            buttonDone_IVA.TabIndex = 3;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(219, 397);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(104, 29);
            buttonHelp_IVA.TabIndex = 4;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            label1.AutoSize = true;
            label1.Location = new Point(28, 21);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 5;
            label1.Text = "Условие";

            label2.Location = new Point(28, 55);
            label2.Name = "label2";
            label2.Size = new Size(405, 149);
            label2.TabIndex = 6;
            label2.Text = "Написать программу, которая выводит таблицу значений функции:\r\nF(x) = (5x + 2.5) / (sin(x) - 2) + 2\r\n(произвести табулирование) f(x) на заданном диапазоне [-5; 5] с шагом 1.\r\nПроизвести проверку деления на ноль. При делении на ноль вернуть значение 0.\r\nЗначения занести в DataGridView. Значения округлить до двух знаков после запятой.";

            label3.AutoSize = true;
            label3.Location = new Point(470, 21);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 7;
            label3.Text = "Результат";

            label4.AutoSize = true;
            label4.Location = new Point(28, 250);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 8;
            label4.Text = "Старт шага";

            label5.AutoSize = true;
            label5.Location = new Point(28, 328);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 9;
            label5.Text = "Конец шага";

            label6.AutoSize = true;
            label6.Location = new Point(28, 216);
            label6.Name = "label6";
            label6.Size = new Size(99, 20);
            label6.TabIndex = 10;
            label6.Text = "Ввод данных";

            chartArea2.Name = "ChartArea1";
            chartFunction_IVA.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartFunction_IVA.Legends.Add(legend2);
            chartFunction_IVA.Location = new Point(802, 55);
            chartFunction_IVA.Name = "chartFunction_IVA";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartFunction_IVA.Series.Add(series2);
            chartFunction_IVA.Size = new Size(400, 371);
            chartFunction_IVA.TabIndex = 11;
            chartFunction_IVA.Text = "chart1";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1226, 450);
            Controls.Add(chartFunction_IVA);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(dataGridViewFunction_IVA);
            Controls.Add(textBoxStopStep_IVA);
            Controls.Add(textBoxStartStep_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Task 2 | Вариант 25 | Изингер В. А. | РППб-26-1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_IVA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_IVA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxStartStep_IVA;
        private TextBox textBoxStopStep_IVA;
        private DataGridView dataGridViewFunction_IVA;
        private Button buttonDone_IVA;
        private Button buttonHelp_IVA;
        private DataGridViewTextBoxColumn columnX_IVA;
        private DataGridViewTextBoxColumn columnFx_IVA;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_IVA;
    }
}
