using Tyuiu.IzingerVA.Sprint6.Task1.V19.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task1.V19
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        public FormMain()
        {
            InitializeComponent();
            textBoxStartStep_IVA.Text = "-5";
            textBoxStopStep_IVA.Text = "5";
            textBoxResult_IVA.ReadOnly = true;
            textBoxResult_IVA.Multiline = true;
            textBoxResult_IVA.WordWrap = false;
            textBoxResult_IVA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxResult_IVA.Font = new System.Drawing.Font("Consolas", 10);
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
                int len = ds.GetMassFunction(startValue, stopValue).Length;
                double[] valueArray = ds.GetMassFunction(startValue, stopValue);
                textBoxResult_IVA.Clear();
                textBoxResult_IVA.AppendText("+-------+---------+" + System.Environment.NewLine);
                textBoxResult_IVA.AppendText("|     X |    f(x) |" + System.Environment.NewLine);
                textBoxResult_IVA.AppendText("+-------+---------+" + System.Environment.NewLine);
                for (int i = 0; i < len; i++)
                {
                    string strLine = System.String.Format("| {0,5} | {1,7:F2} |", startValue, valueArray[i]);
                    textBoxResult_IVA.AppendText(strLine + System.Environment.NewLine);
                    startValue++;
                }
                textBoxResult_IVA.AppendText("+-------+---------+" + System.Environment.NewLine);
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
                "Задание выполнил: Изингер Владислав Александрович\nГруппа: РППб-26-1\nSprint 6 | Task 1 | Variant 19",
                "Справка",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
