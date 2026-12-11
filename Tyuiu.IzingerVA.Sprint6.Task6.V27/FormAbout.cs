namespace Tyuiu.IzingerVA.Sprint6.Task6.V27
{
    public partial class FormAbout : System.Windows.Forms.Form
    {
        public FormAbout()
        {
            InitializeComponent();

            buttonOK_IVA.Click += buttonOK_IVA_Click;
        }

        private void buttonOK_IVA_Click(object? sender, System.EventArgs e)
        {
            Close();
        }
    }
}
