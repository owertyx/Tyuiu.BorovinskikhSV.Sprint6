using System.Drawing.Drawing2D;
using Tyuiu.BorovinskikhSV.Sprint6.Task5.V10.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task5.V10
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
            openFileDialog_BSV.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog_BSV.ShowDialog() != DialogResult.OK) return;

            try
            {
                double[] arr = ds.LoadFromDataFile(openFileDialog_BSV.FileName);
                textBoxPath_BSV.Text = openFileDialog_BSV.FileName;

                dataGridViewResult_BSV.Rows.Clear();
                dataGridViewResult_BSV.Columns.Clear();
                dataGridViewResult_BSV.ColumnCount = 2;
                dataGridViewResult_BSV.Columns[0].HeaderText = "№";
                dataGridViewResult_BSV.Columns[0].Width = 40;
                dataGridViewResult_BSV.Columns[1].HeaderText = "Значение";
                dataGridViewResult_BSV.Columns[1].Width = 120;

                for (int i = 0; i < arr.Length; i++)
                {
                    dataGridViewResult_BSV.Rows.Add(i + 1, arr[i]);
                }

                DrawBars(arr);
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл. Проверьте формат данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawBars(double[] arr)
        {
            int w = pictureBoxChart_BSV.Width;
            int h = pictureBoxChart_BSV.Height;
            Bitmap bmp = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("Segoe UI", 8))
            using (Pen axisPen = new Pen(Color.Black, 1))
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            using (SolidBrush barBrush = new SolidBrush(Color.SteelBlue))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (arr.Length == 0)
                {
                    g.DrawString("Нет данных", font, Brushes.Black, 10, 10);
                    pictureBoxChart_BSV.Image?.Dispose();
                    pictureBoxChart_BSV.Image = bmp;
                    return;
                }

                int left = 50, right = 15, top = 20, bottom = 30;
                int plotW = w - left - right;
                int plotH = h - top - bottom;

                double minY = 0, maxY = 0;
                foreach (double v in arr)
                {
                    if (v < minY) minY = v;
                    if (v > maxY) maxY = v;
                }
                if (maxY == minY) maxY = minY + 1;

                Func<double, float> py = y => (float)(top + (maxY - y) / (maxY - minY) * plotH);

                // сетка и подписи по Y
                for (int i = 0; i <= 5; i++)
                {
                    double yv = minY + (maxY - minY) * i / 5;
                    float yy = py(yv);
                    g.DrawLine(gridPen, left, yy, left + plotW, yy);
                    g.DrawString(yv.ToString("0.#"), font, Brushes.Black, 2, yy - 7);
                }

                g.DrawRectangle(axisPen, left, top, plotW, plotH);
                float zeroY = py(0);
                g.DrawLine(axisPen, left, zeroY, left + plotW, zeroY);

                // столбцы
                int n = arr.Length;
                float slot = (float)plotW / n;
                int labelStep = Math.Max(1, n / 15);

                for (int i = 0; i < n; i++)
                {
                    float x0 = left + i * slot + slot * 0.15f;
                    float bw = slot * 0.7f;
                    float yv = py(arr[i]);
                    float rectTop = Math.Min(yv, zeroY);
                    float rectH = Math.Max(Math.Abs(yv - zeroY), 1);
                    g.FillRectangle(barBrush, x0, rectTop, bw, rectH);

                    if (i % labelStep == 0)
                    {
                        g.DrawString((i + 1).ToString(), font, Brushes.Black, x0, top + plotH + 4);
                        if (n <= 20)
                        {
                            float ty = arr[i] >= 0 ? rectTop - 14 : rectTop + rectH + 1;
                            g.DrawString(arr[i].ToString(), font, Brushes.Black, x0 - 4, ty);
                        }
                    }
                }
            }

            pictureBoxChart_BSV.Image?.Dispose();
            pictureBoxChart_BSV.Image = bmp;
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 | Вариант 10 | Выполнил: Боровинских С.В. | ТИУ",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
