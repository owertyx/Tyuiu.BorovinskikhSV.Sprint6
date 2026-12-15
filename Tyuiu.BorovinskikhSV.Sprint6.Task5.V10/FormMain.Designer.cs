namespace Tyuiu.BorovinskikhSV.Sprint6.Task5.V10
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
            buttonOpen_BSV = new Button();
            textBoxPath_BSV = new TextBox();
            groupBoxResult_BSV = new GroupBox();
            dataGridViewResult_BSV = new DataGridView();
            pictureBoxChart_BSV = new PictureBox();
            buttonHelp_BSV = new Button();
            openFileDialog_BSV = new OpenFileDialog();
            groupBoxResult_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_BSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_BSV).BeginInit();
            SuspendLayout();

            // labelTask_BSV
            labelTask_BSV.Location = new Point(12, 9);
            labelTask_BSV.Size = new Size(760, 65);
            labelTask_BSV.Text = "Таск 5. Вариант 10. Прочитать данные из файла InPutFileTask5V10.txt. " +
                "Вывести в DataGridView все числа, не равные 0, и построить по ним диаграмму. " +
                "Вещественные значения округлены до трёх знаков после запятой.";

            // buttonOpen_BSV
            buttonOpen_BSV.Location = new Point(12, 80);
            buttonOpen_BSV.Size = new Size(160, 30);
            buttonOpen_BSV.Text = "Открыть файл";
            buttonOpen_BSV.Click += buttonOpen_BSV_Click;

            // textBoxPath_BSV
            textBoxPath_BSV.Location = new Point(185, 84);
            textBoxPath_BSV.ReadOnly = true;
            textBoxPath_BSV.Size = new Size(587, 23);

            // groupBoxResult_BSV
            groupBoxResult_BSV.Controls.Add(dataGridViewResult_BSV);
            groupBoxResult_BSV.Location = new Point(12, 125);
            groupBoxResult_BSV.Size = new Size(230, 315);
            groupBoxResult_BSV.Text = "Числа, не равные 0";

            // dataGridViewResult_BSV
            dataGridViewResult_BSV.AllowUserToAddRows = false;
            dataGridViewResult_BSV.AllowUserToDeleteRows = false;
            dataGridViewResult_BSV.ReadOnly = true;
            dataGridViewResult_BSV.RowHeadersVisible = false;
            dataGridViewResult_BSV.Location = new Point(10, 22);
            dataGridViewResult_BSV.Size = new Size(210, 282);

            // pictureBoxChart_BSV
            pictureBoxChart_BSV.BackColor = Color.White;
            pictureBoxChart_BSV.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxChart_BSV.Location = new Point(255, 125);
            pictureBoxChart_BSV.Size = new Size(517, 315);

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
            Controls.Add(buttonOpen_BSV);
            Controls.Add(textBoxPath_BSV);
            Controls.Add(groupBoxResult_BSV);
            Controls.Add(pictureBoxChart_BSV);
            Controls.Add(buttonHelp_BSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 10 | Боровинских С.В.";
            groupBoxResult_BSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_BSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxChart_BSV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelTask_BSV;
        private Button buttonOpen_BSV;
        private TextBox textBoxPath_BSV;
        private GroupBox groupBoxResult_BSV;
        private DataGridView dataGridViewResult_BSV;
        private PictureBox pictureBoxChart_BSV;
        private Button buttonHelp_BSV;
        private OpenFileDialog openFileDialog_BSV;
    }
}
