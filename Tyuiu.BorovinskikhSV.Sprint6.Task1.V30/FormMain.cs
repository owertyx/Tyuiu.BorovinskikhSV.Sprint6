using Tyuiu.BorovinskikhSV.Sprint6.Task1.V30.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task1.V30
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

                double[] res = ds.GetMassFunction(start, stop);

                textBoxResult_BSV.Text = "";
                for (int i = 0; i < res.Length; i++)
                {
                    textBoxResult_BSV.Text += "F(" + (start + i) + ") = " + res[i] + Environment.NewLine;
                }
            }
            catch
            {
                MessageBox.Show("Введите целые числа в поля диапазона.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Выполнил: Боровинских С. В. | СМАРТб-26-1\nСпринт #6 | Вариант 30",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
