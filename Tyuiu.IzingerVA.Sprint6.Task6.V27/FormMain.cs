using Tyuiu.IzingerVA.Sprint6.Task6.V27.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task6.V27
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        private string openFilePath = "";

        public FormMain()
        {
            InitializeComponent();

            textBoxInput_IVA.Multiline = true;
            textBoxInput_IVA.ReadOnly = true;
            textBoxInput_IVA.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;

            textBoxOutput_IVA.Multiline = true;
            textBoxOutput_IVA.ReadOnly = true;
            textBoxOutput_IVA.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;

            buttonDone_IVA.Enabled = false;

            openFileDialogTask_IVA.Title = "Выбор файла";
            openFileDialogTask_IVA.Filter =
                "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            openFileDialogTask_IVA.CheckFileExists = true;
            openFileDialogTask_IVA.CheckPathExists = true;

            buttonOpenFile_IVA.Click += buttonOpenFile_IVA_Click;
            buttonDone_IVA.Click += buttonDone_IVA_Click;
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private void buttonOpenFile_IVA_Click(object? sender, System.EventArgs e)
        {
            if (openFileDialogTask_IVA.ShowDialog() ==
                System.Windows.Forms.DialogResult.OK)
            {
                openFilePath = openFileDialogTask_IVA.FileName;

                textBoxInput_IVA.Text =
                    System.IO.File.ReadAllText(openFilePath);

                textBoxOutput_IVA.Clear();

                buttonDone_IVA.Enabled = true;
            }
        }

        private void buttonDone_IVA_Click(object? sender, System.EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(openFilePath);

                textBoxOutput_IVA.Text = result;
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show(
                    "Ошибка чтения файла!",
                    "Ошибка",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_IVA_Click(object? sender, System.EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
