using Tyuiu.IzingerVA.Sprint6.Task0.V16.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task0.V16
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        public FormMain()
        {
            InitializeComponent();

            textBoxVarX_IVA.Text = "3";
            textBoxResult_IVA.ReadOnly = true;

            buttonDone_IVA.Click += buttonDone_IVA_Click;
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private void buttonDone_IVA_Click(object? sender, System.EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                int x = System.Convert.ToInt32(textBoxVarX_IVA.Text);
                if (x == 0)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "Введите корректные данные!",
                        "Ошибка",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Error);
                    return;
                }

                double res = ds.Calculate(x);

                textBoxResult_IVA.Text = res.ToString("F3");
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
                "Задание выполнил: Изингер Владислав Александрович\nГруппа: РППб-26-1\nSprint 6 | Task 0 | Variant 16",
                "Справка",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
