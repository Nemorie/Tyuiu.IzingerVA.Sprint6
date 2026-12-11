using Tyuiu.IzingerVA.Sprint6.Task7.V11.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task7.V11
{
    public partial class FormMain : Form
    {
        private int[,] inputMatrix = new int[0, 0];
        private int[,] outputMatrix = new int[0, 0];
        private string openFilePath = "";

        public FormMain()
        {
            InitializeComponent();

            dataGridViewIn_IVA.ReadOnly = true;
            dataGridViewIn_IVA.AllowUserToAddRows = false;
            dataGridViewIn_IVA.AllowUserToDeleteRows = false;
            dataGridViewIn_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewOut_IVA.ReadOnly = true;
            dataGridViewOut_IVA.AllowUserToAddRows = false;
            dataGridViewOut_IVA.AllowUserToDeleteRows = false;
            dataGridViewOut_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            buttonDone_IVA.Enabled = false;
            buttonSave_IVA.Enabled = false;

            openFileDialogTask_IVA.Title = "Выберите исходный файл";
            openFileDialogTask_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogTask_IVA.FileName = "InPutFileTask7V11.csv";
            openFileDialogTask_IVA.CheckFileExists = true;
            openFileDialogTask_IVA.CheckPathExists = true;

            saveFileDialogMatrix_IVA.Title = "Сохранить результат";
            saveFileDialogMatrix_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_IVA.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_IVA.DefaultExt = "csv";
            saveFileDialogMatrix_IVA.AddExtension = true;
            saveFileDialogMatrix_IVA.OverwritePrompt = true;

            buttonOpenFile_IVA.Click += buttonOpenFile_IVA_Click;
            buttonDone_IVA.Click += buttonDone_IVA_Click;
            buttonSave_IVA.Click += buttonSave_IVA_Click;
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private int[,] LoadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string[]> rows = new List<string[]>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length > 0)
                {
                    string[] values = line.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < values.Length; j++)
                    {
                        values[j] = values[j].Trim();
                    }
                    rows.Add(values);
                }
            }

            int rowCount = rows.Count;
            int columnCount = rows[0].Length;
            int[,] matrix = new int[rowCount, columnCount];

            for (int i = 0; i < rowCount; i++)
            {
                if (rows[i].Length != columnCount)
                {
                    throw new Exception();
                }

                for (int j = 0; j < columnCount; j++)
                {
                    matrix[i, j] = Convert.ToInt32(rows[i][j]);
                }
            }

            return matrix;
        }

        private void DisplayMatrix(DataGridView grid, int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.ColumnCount = columns;
            grid.RowCount = rows;
            grid.ColumnHeadersVisible = true;
            grid.RowHeadersVisible = false;

            for (int j = 0; j < columns; j++)
            {
                grid.Columns[j].HeaderText = j.ToString();
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonOpenFile_IVA_Click(object? sender, EventArgs e)
        {
            try
            {
                if (openFileDialogTask_IVA.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialogTask_IVA.FileName;
                    inputMatrix = LoadMatrix(openFilePath);
                    DisplayMatrix(dataGridViewIn_IVA, inputMatrix);
                    dataGridViewOut_IVA.Rows.Clear();
                    dataGridViewOut_IVA.Columns.Clear();
                    outputMatrix = new int[0, 0];
                    buttonDone_IVA.Enabled = true;
                    buttonSave_IVA.Enabled = false;
                }
            }
            catch
            {
                MessageBox.Show("Не удалось открыть файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_IVA_Click(object? sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                outputMatrix = ds.GetMatrix(inputMatrix);
                DisplayMatrix(dataGridViewOut_IVA, outputMatrix);
                buttonSave_IVA.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Ошибка обработки матрицы!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_IVA_Click(object? sender, EventArgs e)
        {
            try
            {
                if (saveFileDialogMatrix_IVA.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = new string[outputMatrix.GetLength(0)];
                    for (int i = 0; i < outputMatrix.GetLength(0); i++)
                    {
                        string[] values = new string[outputMatrix.GetLength(1)];
                        for (int j = 0; j < outputMatrix.GetLength(1); j++)
                        {
                            values[j] = outputMatrix[i, j].ToString();
                        }
                        lines[i] = string.Join(";", values);
                    }

                    File.WriteAllLines(saveFileDialogMatrix_IVA.FileName, lines);
                    MessageBox.Show("Файл успешно сохранён!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка сохранения файла!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_IVA_Click(object? sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
