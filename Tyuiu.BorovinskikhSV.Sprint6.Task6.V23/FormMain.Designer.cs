namespace Tyuiu.BorovinskikhSV.Sprint6.Task6.V23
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
            groupBoxIn_BSV = new GroupBox();
            textBoxIn_BSV = new TextBox();
            groupBoxOut_BSV = new GroupBox();
            textBoxOut_BSV = new TextBox();
            buttonOpen_BSV = new Button();
            buttonDone_BSV = new Button();
            buttonHelp_BSV = new Button();
            openFileDialog_BSV = new OpenFileDialog();
            groupBoxIn_BSV.SuspendLayout();
            groupBoxOut_BSV.SuspendLayout();
            SuspendLayout();

            // labelTask_BSV
            labelTask_BSV.Location = new Point(12, 9);
            labelTask_BSV.Size = new Size(660, 65);
            labelTask_BSV.Text = "Таск 6. Вариант 23. Загрузить файл InPutFileTask6V23.txt в textBoxIn " +
                "через openFileDialog. Вывести слова, в которых встречается s, " +
                "в результирующую строку и показать её в textBoxOut.";

            // groupBoxIn_BSV
            groupBoxIn_BSV.Controls.Add(textBoxIn_BSV);
            groupBoxIn_BSV.Location = new Point(12, 80);
            groupBoxIn_BSV.Size = new Size(320, 270);
            groupBoxIn_BSV.Text = "Исходный текст (textBoxIn)";

            // textBoxIn_BSV
            textBoxIn_BSV.Location = new Point(10, 22);
            textBoxIn_BSV.Multiline = true;
            textBoxIn_BSV.ReadOnly = true;
            textBoxIn_BSV.ScrollBars = ScrollBars.Vertical;
            textBoxIn_BSV.Size = new Size(300, 238);

            // groupBoxOut_BSV
            groupBoxOut_BSV.Controls.Add(textBoxOut_BSV);
            groupBoxOut_BSV.Location = new Point(345, 80);
            groupBoxOut_BSV.Size = new Size(320, 270);
            groupBoxOut_BSV.Text = "Результат (textBoxOut)";

            // textBoxOut_BSV
            textBoxOut_BSV.Location = new Point(10, 22);
            textBoxOut_BSV.Multiline = true;
            textBoxOut_BSV.ReadOnly = true;
            textBoxOut_BSV.ScrollBars = ScrollBars.Vertical;
            textBoxOut_BSV.Size = new Size(300, 238);

            // buttonOpen_BSV
            buttonOpen_BSV.Location = new Point(12, 365);
            buttonOpen_BSV.Size = new Size(150, 34);
            buttonOpen_BSV.Text = "Открыть файл";
            buttonOpen_BSV.Click += buttonOpen_BSV_Click;

            // buttonDone_BSV
            buttonDone_BSV.Enabled = false;
            buttonDone_BSV.Location = new Point(175, 365);
            buttonDone_BSV.Size = new Size(150, 34);
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.Click += buttonDone_BSV_Click;

            // buttonHelp_BSV
            buttonHelp_BSV.Location = new Point(515, 365);
            buttonHelp_BSV.Size = new Size(150, 34);
            buttonHelp_BSV.Text = "Помощь";
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(677, 411);
            Controls.Add(labelTask_BSV);
            Controls.Add(groupBoxIn_BSV);
            Controls.Add(groupBoxOut_BSV);
            Controls.Add(buttonOpen_BSV);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonHelp_BSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 23 | Боровинских С.В.";
            groupBoxIn_BSV.ResumeLayout(false);
            groupBoxIn_BSV.PerformLayout();
            groupBoxOut_BSV.ResumeLayout(false);
            groupBoxOut_BSV.PerformLayout();
            ResumeLayout(false);
        }

        private Label labelTask_BSV;
        private GroupBox groupBoxIn_BSV;
        private TextBox textBoxIn_BSV;
        private GroupBox groupBoxOut_BSV;
        private TextBox textBoxOut_BSV;
        private Button buttonOpen_BSV;
        private Button buttonDone_BSV;
        private Button buttonHelp_BSV;
        private OpenFileDialog openFileDialog_BSV;
    }
}
