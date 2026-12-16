using System.Text;
using System.Windows.Forms;
using Tyuiu.BorovinskikhSV.Sprint6.Task7.V21.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task7.V21
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpen_BSV_Click(object sender, EventArgs e)
        {
            if (openFileDialog_BSV.ShowDialog() != DialogResult.OK) return;

            try
            {
                string path = openFileDialog_BSV.FileName;

                // исходная матрица (без изменений)
                string[] lines = File.ReadAllLines(path)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .ToArray();

                char[] separators = { ';', ',' };
                int rows = lines.Length;
                int columns = lines[0].Split(separators).Length;

                int[,] source = new int[rows, columns];

                for (int i = 0; i < rows; i++)
                {
                    string[] values = lines[i].Split(separators);

                    for (int j = 0; j < columns; j++)
                    {
                        source[i, j] = Convert.ToInt32(values[j].Trim());
                    }
                }

                ShowMatrix(dataGridViewIn_BSV, source);
                ShowMatrix(dataGridViewOut_BSV, ds.GetMatrix(path));

                buttonSave_BSV.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить файл: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_BSV_Click(object sender, EventArgs e)
        {
            saveFileDialog_BSV.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog_BSV.ShowDialog() != DialogResult.OK) return;

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < dataGridViewOut_BSV.RowCount; i++)
            {
                for (int j = 0; j < dataGridViewOut_BSV.ColumnCount; j++)
                {
                    result.Append(dataGridViewOut_BSV.Rows[i].Cells[j].Value);
                    if (j < dataGridViewOut_BSV.ColumnCount - 1) result.Append(';');
                }
                result.AppendLine();
            }

            File.WriteAllText(saveFileDialog_BSV.FileName, result.ToString());
            MessageBox.Show("Файл сохранён", "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonInfo_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7, вариант 21. Выполнил: Боровинских С.В.", "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            grid.Columns.Clear();
            grid.ColumnCount = columns;
            grid.RowCount = rows;

            for (int j = 0; j < columns; j++)
            {
                grid.Columns[j].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j];

                }
            }
        }
    }
}