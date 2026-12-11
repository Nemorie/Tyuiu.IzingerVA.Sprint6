using Tyuiu.IzingerVA.Sprint6.Task2.V25.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task2.V25
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        public FormMain()
        {
            InitializeComponent();

            textBoxStartStep_IVA.Text = "-5";
            textBoxStopStep_IVA.Text = "5";

            dataGridViewFunction_IVA.AllowUserToAddRows = false;
            dataGridViewFunction_IVA.AllowUserToDeleteRows = false;
            dataGridViewFunction_IVA.ReadOnly = true;
            dataGridViewFunction_IVA.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            if (dataGridViewFunction_IVA.Columns.Count == 0)
            {
                dataGridViewFunction_IVA.Columns.Add("columnX_IVA", "X");
                dataGridViewFunction_IVA.Columns.Add("columnFx_IVA", "F(X)");
            }
            dataGridViewFunction_IVA.Columns[0].HeaderText = "X";
            dataGridViewFunction_IVA.Columns[1].HeaderText = "F(X)";
            chartFunction_IVA.Series.Clear();
            chartFunction_IVA.ChartAreas.Clear();
            chartFunction_IVA.Titles.Clear();
            System.Windows.Forms.DataVisualization.Charting.ChartArea area =
                new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            area.AxisX.Title = "X";
            area.AxisY.Title = "F(X)";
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
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private void buttonDone_IVA_Click(object? sender, System.EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int startValue = System.Convert.ToInt32(textBoxStartStep_IVA.Text);
                int stopValue = System.Convert.ToInt32(textBoxStopStep_IVA.Text);
                double[] valueArray = ds.GetMassFunction(startValue, stopValue);
                dataGridViewFunction_IVA.Rows.Clear();
                chartFunction_IVA.Series["F(x)"].Points.Clear();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    int x = startValue + i;
                    dataGridViewFunction_IVA.Rows.Add(x, valueArray[i].ToString("F2"));
                    chartFunction_IVA.Series["F(x)"].Points.AddXY(x, valueArray[i]);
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

        private void buttonHelp_IVA_Click(object? sender, System.EventArgs e)
        {
            System.Windows.Forms.MessageBox.Show(
                "Задание выполнил: Изингер Владислав Александрович\nГруппа: РППб-26-1\nSprint 6 | Task 2 | Variant 25",
                "Справка",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
