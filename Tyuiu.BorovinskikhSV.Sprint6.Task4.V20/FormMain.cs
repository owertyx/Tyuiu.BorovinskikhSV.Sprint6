using System.Drawing.Drawing2D;
using Tyuiu.BorovinskikhSV.Sprint6.Task4.V20.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task4.V20
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxStart_BSV.Text);
                int stop = Convert.ToInt32(textBoxStop_BSV.Text);
                if (start > stop)
                {
                    MessageBox.Show("Начало диапазона больше конца", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] arr = ds.GetMassFunction(start, stop);

                textBoxResult_BSV.Clear();
                for (int i = 0; i < arr.Length; i++)
                {
                    textBoxResult_BSV.AppendText("x = " + (start + i) + "   F(x) = " + arr[i] + Environment.NewLine);
                }

                DrawGraph(arr, start);
                buttonSave_BSV.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Введите целые числа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawGraph(double[] arr, int start)
        {
            int w = pictureBoxChart_BSV.Width;
            int h = pictureBoxChart_BSV.Height;
            Bitmap bmp = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("Segoe UI", 8))
            using (Pen axisPen = new Pen(Color.Black, 1))
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            using (Pen linePen = new Pen(Color.RoyalBlue, 2))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int left = 50, right = 15, top = 15, bottom = 30;
                int plotW = w - left - right;
                int plotH = h - top - bottom;

                double minY = arr[0], maxY = arr[0];
                foreach (double v in arr)
                {
                    if (v < minY) minY = v;
                    if (v > maxY) maxY = v;
                }
                if (minY > 0) minY = 0;
                if (maxY < 0) maxY = 0;
                if (maxY == minY) maxY = minY + 1;

                int n = arr.Length;
                double minX = start;
                double maxX = start + Math.Max(n - 1, 1);

                Func<double, float> px = x => (float)(left + (x - minX) / (maxX - minX) * plotW);
                Func<double, float> py = y => (float)(top + (maxY - y) / (maxY - minY) * plotH);

                // горизонтальная сетка и подписи по Y
                for (int i = 0; i <= 5; i++)
                {
                    double yv = minY + (maxY - minY) * i / 5;
                    float yy = py(yv);
                    g.DrawLine(gridPen, left, yy, left + plotW, yy);
                    g.DrawString(yv.ToString("0.#"), font, Brushes.Black, 2, yy - 7);
                }

                // подписи по X
                int step = Math.Max(1, n / 10);
                for (int i = 0; i < n; i += step)
                {
                    float xx = px(start + i);
                    g.DrawLine(gridPen, xx, top, xx, top + plotH);
                    g.DrawString((start + i).ToString(), font, Brushes.Black, xx - 8, top + plotH + 4);
                }

                // оси
                g.DrawRectangle(axisPen, left, top, plotW, plotH);
                float zeroY = py(0);
                g.DrawLine(axisPen, left, zeroY, left + plotW, zeroY);
                if (minX <= 0 && maxX >= 0)
                {
                    float zeroX = px(0);
                    g.DrawLine(axisPen, zeroX, top, zeroX, top + plotH);
                }

                // график
                PointF[] pts = new PointF[n];
                for (int i = 0; i < n; i++)
                {
                    pts[i] = new PointF(px(start + i), py(arr[i]));
                }
                if (n >= 2) g.DrawLines(linePen, pts);
                foreach (PointF p in pts)
                {
                    g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
                }
            }

            pictureBoxChart_BSV.Image?.Dispose();
            pictureBoxChart_BSV.Image = bmp;
        }

        private void buttonSave_BSV_Click(object sender, EventArgs e)
        {
            saveFileDialog_BSV.FileName = "OutPutFileTask4V20.txt";
            saveFileDialog_BSV.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (saveFileDialog_BSV.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog_BSV.FileName, textBoxResult_BSV.Text);
                MessageBox.Show("Файл сохранён", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 | Вариант 20 | Выполнил: Боровинских С.В. | ТИУ",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
