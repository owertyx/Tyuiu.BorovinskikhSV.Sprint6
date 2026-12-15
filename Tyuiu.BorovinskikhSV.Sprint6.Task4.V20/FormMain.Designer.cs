
using Tyuiu.BorovinskikhSV.Sprint6.Task4.V20.Lib;
namespace Tyuiu.BorovinskikhSV.Sprint6.Task4.V20
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTask_BSV = new Label();
            groupBoxRange_BSV = new GroupBox();
            labelStart_BSV = new Label();
            textBoxStart_BSV = new TextBox();
            labelStop_BSV = new Label();
            textBoxStop_BSV = new TextBox();
            groupBoxResult_BSV = new GroupBox();
            textBoxResult_BSV = new TextBox();
            pictureBoxChart_BSV = new PictureBox();
            buttonDone_BSV = new Button();
            buttonSave_BSV = new Button();
            buttonHelp_BSV = new Button();
            saveFileDialog_BSV = new SaveFileDialog();
            groupBoxRange_BSV.SuspendLayout();
            groupBoxResult_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_BSV).BeginInit();
            SuspendLayout();

            // labelTask_BSV
            labelTask_BSV.Location = new Point(12, 9);
            labelTask_BSV.Size = new Size(760, 65);
            labelTask_BSV.Text = "Таск 4. Вариант 20. Табулирование функции " +
                "F(x) = (sin(x) - 2x) / (3x - 1) + sin(x) - 3x + 2 на заданном диапазоне с шагом 1. " +
                "При делении на ноль возвращается 0, результат округляется до двух знаков.";

            // groupBoxRange_BSV
            groupBoxRange_BSV.Controls.Add(labelStart_BSV);
            groupBoxRange_BSV.Controls.Add(textBoxStart_BSV);
            groupBoxRange_BSV.Controls.Add(labelStop_BSV);
            groupBoxRange_BSV.Controls.Add(textBoxStop_BSV);
            groupBoxRange_BSV.Location = new Point(12, 80);
            groupBoxRange_BSV.Size = new Size(230, 100);
            groupBoxRange_BSV.Text = "Диапазон";

            // labelStart_BSV
            labelStart_BSV.Location = new Point(10, 28);
            labelStart_BSV.Size = new Size(110, 23);
            labelStart_BSV.Text = "Начало:";

            // textBoxStart_BSV
            textBoxStart_BSV.Location = new Point(125, 25);
            textBoxStart_BSV.Size = new Size(90, 23);
            textBoxStart_BSV.Text = "-5";

            // labelStop_BSV
            labelStop_BSV.Location = new Point(10, 63);
            labelStop_BSV.Size = new Size(110, 23);
            labelStop_BSV.Text = "Конец:";

            // textBoxStop_BSV
            textBoxStop_BSV.Location = new Point(125, 60);
            textBoxStop_BSV.Size = new Size(90, 23);
            textBoxStop_BSV.Text = "5";

            // groupBoxResult_BSV
            groupBoxResult_BSV.Controls.Add(textBoxResult_BSV);
            groupBoxResult_BSV.Location = new Point(12, 190);
            groupBoxResult_BSV.Size = new Size(230, 250);
            groupBoxResult_BSV.Text = "Таблица значений";

            // textBoxResult_BSV
            textBoxResult_BSV.Location = new Point(10, 22);
            textBoxResult_BSV.Multiline = true;
            textBoxResult_BSV.ReadOnly = true;
            textBoxResult_BSV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_BSV.Size = new Size(210, 218);

            // pictureBoxChart_BSV
            pictureBoxChart_BSV.BackColor = Color.White;
            pictureBoxChart_BSV.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChart_BSV.Location = new Point(255, 80);
            pictureBoxChart_BSV.Size = new Size(517, 360);

            // buttonDone_BSV
            buttonDone_BSV.Location = new Point(255, 455);
            buttonDone_BSV.Size = new Size(140, 34);
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.Click += buttonDone_BSV_Click;

            // buttonSave_BSV
            buttonSave_BSV.Enabled = false;
            buttonSave_BSV.Location = new Point(410, 455);
            buttonSave_BSV.Size = new Size(140, 34);
            buttonSave_BSV.Text = "Сохранить";
            buttonSave_BSV.Click += buttonSave_BSV_Click;

            // buttonHelp_BSV
            buttonHelp_BSV.Location = new Point(632, 455);
            buttonHelp_BSV.Size = new Size(140, 34);
            buttonHelp_BSV.Text = "Помощь";
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 501);
            Controls.Add(labelTask_BSV);
            Controls.Add(groupBoxRange_BSV);
            Controls.Add(groupBoxResult_BSV);
            Controls.Add(pictureBoxChart_BSV);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonSave_BSV);
            Controls.Add(buttonHelp_BSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 20 | Боровинских С.В.";
            groupBoxRange_BSV.ResumeLayout(false);
            groupBoxRange_BSV.PerformLayout();
            groupBoxResult_BSV.ResumeLayout(false);
            groupBoxResult_BSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_BSV).EndInit();
            ResumeLayout(false);
        }

        private Label labelTask_BSV;
        private GroupBox groupBoxRange_BSV;
        private Label labelStart_BSV;
        private TextBox textBoxStart_BSV;
        private Label labelStop_BSV;
        private TextBox textBoxStop_BSV;
        private GroupBox groupBoxResult_BSV;
        private TextBox textBoxResult_BSV;
        private PictureBox pictureBoxChart_BSV;
        private Button buttonDone_BSV;
        private Button buttonSave_BSV;
        private Button buttonHelp_BSV;
        private SaveFileDialog saveFileDialog_BSV;
    }
}
