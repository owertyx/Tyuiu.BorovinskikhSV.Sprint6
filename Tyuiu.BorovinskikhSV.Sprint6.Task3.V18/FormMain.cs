using System.Drawing.Drawing2D;

using Tyuiu.BorovinskikhSV.Sprint6.Task3.V18.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task3.V18
{
    public partial class FormMain : Form
    {

        
            DataService ds = new DataService();
        int[,] matrix = {
            { -19, -19, 1, 18, 7 },
            { 5, 3, -4, -6, -12 },
            { -15, 6, 2, 2, -14 },
            { -9, -10, 15, -5, -6 },
            { -13, -15, -9, 7, 1 }
        };    

        public FormMain()
        {
            InitializeComponent();
        }

        static void Fill(DataGridView grid, int[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.ColumnCount = cols;
            for (int j = 0; j < cols; j++) grid.Columns[j].Width = 40;
            grid.RowCount = rows;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    grid.Rows[i].Cells[j].Value = m[i, j];
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            Fill(dataGridViewIn_BSV, matrix);
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            Fill(dataGridViewOut_BSV, ds.Calculate(matrix));
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 | Вариант 18 | Выполнил: Боровинских С.В. | ТИУ",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
