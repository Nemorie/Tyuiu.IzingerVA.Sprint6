using Tyuiu.IzingerVA.Sprint6.Task3.V12.Lib;

namespace Tyuiu.IzingerVA.Sprint6.Task3.V12
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        int[,] mtrx = new int[5, 5]
        {
            {  -6, -13,  -1,  -7, 10 },
            {  14, -18,  18,   1, 11 },
            {  -2, -17, -15, -10, -8 },
            {  19,  -4,  -6, -11,  8 },
            { -17,  17,  14,  13, 19 }
        };

        public FormMain()
        {
            InitializeComponent();

            Load += FormMain_Load;
            buttonDone_IVA.Click += buttonDone_IVA_Click;
            buttonHelp_IVA.Click += buttonHelp_IVA_Click;
        }

        private void FormMain_Load(object? sender, System.EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.GetUpperBound(1) + 1;
            dataGridViewMatrix_IVA.AllowUserToAddRows = false;
            dataGridViewMatrix_IVA.AllowUserToDeleteRows = false;
            dataGridViewMatrix_IVA.ReadOnly = true;
            dataGridViewMatrix_IVA.ColumnCount = columns;
            dataGridViewMatrix_IVA.RowCount = rows;
            dataGridViewMatrix_IVA.ColumnHeadersVisible = true;
            dataGridViewMatrix_IVA.RowHeadersVisible = false;
            dataGridViewMatrix_IVA.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_IVA.Columns[i].Width = 55;
                dataGridViewMatrix_IVA.Columns[i].HeaderText = i.ToString();
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_IVA.Rows[i].Cells[j].Value =
                        System.Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_IVA_Click(object? sender, System.EventArgs e)
        {
            DataService ds = new DataService();
            int[,] res = ds.Calculate(mtrx);
            for (int i = 0; i < res.GetLength(0); i++)
            {
                for (int j = 0; j < res.GetLength(1); j++)
                {
                    dataGridViewMatrix_IVA.Rows[i].Cells[j].Value =
                        System.Convert.ToString(res[i, j]);
                }
            }
        }

        private void buttonHelp_IVA_Click(object? sender, System.EventArgs e)
        {
            System.Windows.Forms.MessageBox.Show(
                "Задание выполнил: Изингер Владислав Александрович\nГруппа: РППб-26-1\nСпринт 6 | Таск 3 | Вариант 12",
                "Справка",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
