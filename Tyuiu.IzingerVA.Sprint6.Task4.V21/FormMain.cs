using Tyuiu.IzingerVA.Sprint6.Task4.V21.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task4.V21
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        public FormMain()
        {
            InitializeComponent();
            textBoxStartStep_IVA.Text = "-5";
            textBoxStopStep_IVA.Text = "5";
            textBoxResult_IVA.Multiline = true;
            textBoxResult_IVA.ReadOnly = true;
            textBoxResult_IVA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            chartFunction_IVA.Series.Clear();
            chartFunction_IVA.ChartAreas.Clear();
            chartFunction_IVA.Titles.Clear();
            System.Windows.Forms.DataVisualization.Charting.ChartArea area =
                new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            area.AxisX.Title = "Ось X";
            area.AxisY.Title = "Ось Y";
            area.AxisX.Interval = 1;
            chartFunction_IVA.ChartAreas.Add(area);
            chartFunction_IVA.Titles.Add("График функции F(x)");

            System.Windows.Forms.DataVisualization.Charting.Series series =
                new System.Windows.Forms.DataVisualization.Charting.Series("F(x)");
            series.ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series.ChartArea = "MainArea";
            series.BorderWidth = 2;
            chartFunction_IVA.Series.Add(series);
            buttonDone_IVA.Click += buttonDone_IVA_Click;
            buttonSave_IVA.Click += buttonSave_IVA_Click;
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private void buttonDone_IVA_Click(object? sender, System.EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int startStep = System.Convert.ToInt32(textBoxStartStep_IVA.Text);
                int stopStep = System.Convert.ToInt32(textBoxStopStep_IVA.Text);
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_IVA.Clear();
                chartFunction_IVA.Series[0].Points.Clear();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    chartFunction_IVA.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_IVA.AppendText(
                        valueArray[i].ToString("F2") + System.Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show(
                    "Введите корректные данные!",
                    "Ошибка",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void buttonSave_IVA_Click(object? sender, System.EventArgs e)
        {
            try
            {
                string path = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(),
                    "OutPutFileTask4V21.txt");

                System.IO.File.WriteAllText(path, textBoxResult_IVA.Text);

                System.Windows.Forms.MessageBox.Show(
                    "Файл успешно сохранён!\n" + path,
                    "Сохранение",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show(
                    "Ошибка сохранения файла!",
                    "Ошибка",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_IVA_Click(object? sender, System.EventArgs e)
        {
            System.Windows.Forms.MessageBox.Show(
                "Задание выполнил: Изингер Владислав Александрович\nГруппа: РППб-26-1\nСпринт 6 | Задание 4 | Вариант 21",
                "Справка",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
