using Tyuiu.BorovinskikhSV.Sprint6.Task6.V23.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task6.V23
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string openFilePath;

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpen_BSV_Click(object sender, EventArgs e)
        {
            openFileDialog_BSV.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog_BSV.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialog_BSV.FileName;
                textBoxIn_BSV.Text = File.ReadAllText(openFilePath);
                textBoxOut_BSV.Clear();
                buttonDone_BSV.Enabled = true;
            }
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxOut_BSV.Text = ds.CollectTextFromFile(openFilePath);
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 | Вариант 23 | Выполнил: Боровинских С.В. | ТИУ",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
