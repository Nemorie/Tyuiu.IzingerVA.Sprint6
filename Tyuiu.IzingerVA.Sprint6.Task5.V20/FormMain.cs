using Tyuiu.IzingerVA.Sprint6.Task5.V20.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task5.V20
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        private string filePath = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "InPutFileTask5V20.txt");

        public FormMain()
        {
            InitializeComponent();

            dataGridViewData_IVA.AllowUserToAddRows = false;
            dataGridViewData_IVA.AllowUserToDeleteRows = false;
            dataGridViewData_IVA.ReadOnly = true;
            dataGridViewData_IVA.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewData_IVA.RowHeadersVisible = true;
            dataGridViewData_IVA.RowHeadersWidth = 50;

            if (dataGridViewData_IVA.Columns.Count == 0)
            {
                dataGridViewData_IVA.Columns.Add("columnValue_IVA", "Значение");
            }

            chartFunction_IVA.Series.Clear();
            chartFunction_IVA.ChartAreas.Clear();
            chartFunction_IVA.Titles.Clear();

            System.Windows.Forms.DataVisualization.Charting.ChartArea area =
                new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");

            area.AxisX.Title = "Номер";
            area.AxisY.Title = "Значение";

            chartFunction_IVA.ChartAreas.Add(area);
            chartFunction_IVA.Titles.Add("Диаграмма чисел, кратных 2");

            System.Windows.Forms.DataVisualization.Charting.Series series =
                new System.Windows.Forms.DataVisualization.Charting.Series("Значения");

            series.ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            series.ChartArea = "MainArea";
            series.Color = System.Drawing.Color.LimeGreen;
            series.IsVisibleInLegend = false;

            chartFunction_IVA.Series.Add(series);

            buttonDone_IVA.Click += buttonDone_IVA_Click;
            buttonOpenFile_IVA.Click += buttonOpenFile_IVA_Click;
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private void buttonDone_IVA_Click(object? sender, System.EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                double[] valueArray = ds.LoadFromDataFile(filePath);

                dataGridViewData_IVA.Rows.Clear();
                chartFunction_IVA.Series[0].Points.Clear();

                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewData_IVA.Rows.Add(valueArray[i].ToString("F3"));

                    dataGridViewData_IVA.Rows[i].HeaderCell.Value =
                        i.ToString();

                    chartFunction_IVA.Series[0].Points.AddXY(i, valueArray[i]);
                }
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show(
                    "Не удалось прочитать файл. Проверьте путь к файлу!",
                    "Ошибка",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_IVA_Click(object? sender, System.EventArgs e)
        {
            using (System.Windows.Forms.OpenFileDialog dialog =
                new System.Windows.Forms.OpenFileDialog())
            {
                dialog.InitialDirectory = System.IO.Path.GetTempPath();
                dialog.FileName = "InPutFileTask5V20.txt";
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    filePath = dialog.FileName;
                }
            }
        }

        private void buttonHelp_IVA_Click(object? sender, System.EventArgs e)
        {
            System.Windows.Forms.MessageBox.Show(
                "Задание выполнил: Изингер Владислав Александрович\nГруппа: РППб-26-1\nСпринт 6 | Задание 5 | Вариант 20",
                "Справка",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
