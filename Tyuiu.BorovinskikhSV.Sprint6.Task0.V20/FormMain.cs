using System;
using System.Windows.Forms;
using Tyuiu.BorovinskikhSV.Sprint6.Task0.V20.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task0.V20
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
                int x = Convert.ToInt32(textBoxX_BSV.Text);
                textBoxResult_BSV.Text = ds.Calculate(x).ToString();
            }
            catch
            {
                MessageBox.Show("Введите целое число в поле X.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Выполнил: Боровинских С. В. | СМАРТб-26-1\nСпринт #6 | Вариант 20",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

    

