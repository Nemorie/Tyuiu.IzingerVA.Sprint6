namespace Tyuiu.IzingerVA.Sprint6.Task7.V11
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
            buttonOK_IVA.Click += buttonOK_IVA_Click;
        }

        private void buttonOK_IVA_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
