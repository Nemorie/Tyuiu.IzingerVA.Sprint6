namespace Tyuiu.IzingerVA.Sprint6.Task4.V21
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
            labelInput_IVA = new Label();
            labelStartStep_IVA = new Label();
            labelStopStep_IVA = new Label();
            labelOutput_IVA = new Label();
            textBoxStartStep_IVA = new TextBox();
            textBoxStopStep_IVA = new TextBox();
            textBoxResult_IVA = new TextBox();
            chartFunction_IVA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_IVA = new Button();
            buttonSave_IVA = new Button();
            buttonHelp_IVA = new Button();
            ((System.ComponentModel.ISupportInitialize)chartFunction_IVA).BeginInit();
            SuspendLayout();

            labelCondition_IVA.AutoSize = true;
            labelCondition_IVA.Location = new Point(12, 9);
            labelCondition_IVA.Name = "labelCondition_IVA";
            labelCondition_IVA.Size = new Size(67, 20);
            labelCondition_IVA.TabIndex = 0;
            labelCondition_IVA.Text = "Условие";

            labelConditionText_IVA.Location = new Point(12, 38);
            labelConditionText_IVA.Name = "labelConditionText_IVA";
            labelConditionText_IVA.Size = new Size(306, 186);
            labelConditionText_IVA.TabIndex = 1;
            labelConditionText_IVA.Text = "Написать программу, которая выводит таблицу значений функции:\r\nF(x) = (2cos(x) + 2) / (2x - 1) + cos(x) - 5x + 3\r\n(произвести табулирование) f(x) на заданном диапазоне [-5; 5] с шагом 1.\r\nПроизвести проверку деления на ноль. При делении на ноль вернуть значение 0.\r\nОкруглить до двух знаков после запятой.\r\nРезультат вывести в TextBox, построить график и сохранить в файл OutPutFileTask4V21.txt.";

            labelInput_IVA.AutoSize = true;
            labelInput_IVA.Location = new Point(12, 237);
            labelInput_IVA.Name = "labelInput_IVA";
            labelInput_IVA.Size = new Size(99, 20);
            labelInput_IVA.TabIndex = 2;
            labelInput_IVA.Text = "Ввод данных";

            labelStartStep_IVA.AutoSize = true;
            labelStartStep_IVA.Location = new Point(12, 268);
            labelStartStep_IVA.Name = "labelStartStep_IVA";
            labelStartStep_IVA.Size = new Size(85, 20);
            labelStartStep_IVA.TabIndex = 3;
            labelStartStep_IVA.Text = "Старт шага";

            labelStopStep_IVA.AutoSize = true;
            labelStopStep_IVA.Location = new Point(171, 268);
            labelStopStep_IVA.Name = "labelStopStep_IVA";
            labelStopStep_IVA.Size = new Size(91, 20);
            labelStopStep_IVA.TabIndex = 4;
            labelStopStep_IVA.Text = "Конец шага";

            labelOutput_IVA.AutoSize = true;
            labelOutput_IVA.Location = new Point(400, 9);
            labelOutput_IVA.Name = "labelOutput_IVA";
            labelOutput_IVA.Size = new Size(75, 20);
            labelOutput_IVA.TabIndex = 5;
            labelOutput_IVA.Text = "Результат";

            textBoxStartStep_IVA.Location = new Point(12, 297);
            textBoxStartStep_IVA.Name = "textBoxStartStep_IVA";
            textBoxStartStep_IVA.Size = new Size(125, 27);
            textBoxStartStep_IVA.TabIndex = 6;

            textBoxStopStep_IVA.Location = new Point(171, 297);
            textBoxStopStep_IVA.Name = "textBoxStopStep_IVA";
            textBoxStopStep_IVA.Size = new Size(125, 27);
            textBoxStopStep_IVA.TabIndex = 7;

            textBoxResult_IVA.Location = new Point(400, 38);
            textBoxResult_IVA.Multiline = true;
            textBoxResult_IVA.Name = "textBoxResult_IVA";
            textBoxResult_IVA.ReadOnly = true;
            textBoxResult_IVA.ScrollBars = ScrollBars.Vertical;
            textBoxResult_IVA.Size = new Size(285, 172);
            textBoxResult_IVA.TabIndex = 8;

            chartArea1.Name = "ChartArea1";
            chartFunction_IVA.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_IVA.Legends.Add(legend1);
            chartFunction_IVA.Location = new Point(400, 237);
            chartFunction_IVA.Name = "chartFunction_IVA";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_IVA.Series.Add(series1);
            chartFunction_IVA.Size = new Size(285, 249);
            chartFunction_IVA.TabIndex = 9;
            chartFunction_IVA.Text = "chart1";

            buttonDone_IVA.Location = new Point(12, 341);
            buttonDone_IVA.Name = "buttonDone_IVA";
            buttonDone_IVA.Size = new Size(105, 29);
            buttonDone_IVA.TabIndex = 10;
            buttonDone_IVA.Text = "Выполнить";
            buttonDone_IVA.UseVisualStyleBackColor = true;

            buttonSave_IVA.Location = new Point(123, 341);
            buttonSave_IVA.Name = "buttonSave_IVA";
            buttonSave_IVA.Size = new Size(105, 29);
            buttonSave_IVA.TabIndex = 11;
            buttonSave_IVA.Text = "Сохранить";
            buttonSave_IVA.UseVisualStyleBackColor = true;

            buttonHelp_IVA.Location = new Point(234, 341);
            buttonHelp_IVA.Name = "buttonHelp_IVA";
            buttonHelp_IVA.Size = new Size(105, 29);
            buttonHelp_IVA.TabIndex = 12;
            buttonHelp_IVA.Text = "Справка";
            buttonHelp_IVA.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(713, 513);
            Controls.Add(buttonHelp_IVA);
            Controls.Add(buttonSave_IVA);
            Controls.Add(buttonDone_IVA);
            Controls.Add(chartFunction_IVA);
            Controls.Add(textBoxResult_IVA);
            Controls.Add(textBoxStopStep_IVA);
            Controls.Add(textBoxStartStep_IVA);
            Controls.Add(labelOutput_IVA);
            Controls.Add(labelStopStep_IVA);
            Controls.Add(labelStartStep_IVA);
            Controls.Add(labelInput_IVA);
            Controls.Add(labelConditionText_IVA);
            Controls.Add(labelCondition_IVA);
            Name = "FormMain";
            Text = "Спринт 6 | Задание 4 | Вариант 21 | Изингер В. А. | РППб-26-1";
            ((System.ComponentModel.ISupportInitialize)chartFunction_IVA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelCondition_IVA;
        private Label labelConditionText_IVA;
        private Label labelInput_IVA;
        private Label labelStartStep_IVA;
        private Label labelStopStep_IVA;
        private Label labelOutput_IVA;
        private TextBox textBoxStartStep_IVA;
        private TextBox textBoxStopStep_IVA;
        private TextBox textBoxResult_IVA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_IVA;
        private Button buttonDone_IVA;
        private Button buttonSave_IVA;
        private Button buttonHelp_IVA;
    }
}
