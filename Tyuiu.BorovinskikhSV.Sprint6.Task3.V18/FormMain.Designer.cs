namespace Tyuiu.BorovinskikhSV.Sprint6.Task3.V18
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
            dataGridViewIn_BSV = new DataGridView();
            groupBoxOut_BSV = new GroupBox();
            dataGridViewOut_BSV = new DataGridView();
            buttonDone_BSV = new Button();
            buttonHelp_BSV = new Button();
            groupBoxIn_BSV.SuspendLayout();
            groupBoxOut_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_BSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BSV).BeginInit();
            SuspendLayout();

            // labelTask_BSV
            labelTask_BSV.Location = new Point(12, 9);
            labelTask_BSV.Size = new Size(560, 60);
            labelTask_BSV.Text = "Таск 3. Вариант 18. Дан массив 5 на 5 элементов. " +
                "Заменить чётные значения в четвёртой строке на 0. Результат вывести в DataGridView.";

            // groupBoxIn_BSV
            groupBoxIn_BSV.Controls.Add(dataGridViewIn_BSV);
            groupBoxIn_BSV.Location = new Point(12, 80);
            groupBoxIn_BSV.Size = new Size(270, 190);
            groupBoxIn_BSV.Text = "Исходная матрица";

            // dataGridViewIn_BSV
            dataGridViewIn_BSV.AllowUserToAddRows = false;
            dataGridViewIn_BSV.ColumnHeadersVisible = false;
            dataGridViewIn_BSV.RowHeadersVisible = false;
            dataGridViewIn_BSV.ReadOnly = true;
            dataGridViewIn_BSV.Location = new Point(10, 22);
            dataGridViewIn_BSV.Size = new Size(250, 155);

            // groupBoxOut_BSV
            groupBoxOut_BSV.Controls.Add(dataGridViewOut_BSV);
            groupBoxOut_BSV.Location = new Point(300, 80);
            groupBoxOut_BSV.Size = new Size(270, 190);
            groupBoxOut_BSV.Text = "Результат";

            // dataGridViewOut_BSV
            dataGridViewOut_BSV.AllowUserToAddRows = false;
            dataGridViewOut_BSV.ColumnHeadersVisible = false;
            dataGridViewOut_BSV.RowHeadersVisible = false;
            dataGridViewOut_BSV.ReadOnly = true;
            dataGridViewOut_BSV.Location = new Point(10, 22);
            dataGridViewOut_BSV.Size = new Size(250, 155);

            // buttonDone_BSV
            buttonDone_BSV.Location = new Point(300, 285);
            buttonDone_BSV.Size = new Size(120, 32);
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.Click += buttonDone_BSV_Click;

            // buttonHelp_BSV
            buttonHelp_BSV.Location = new Point(450, 285);
            buttonHelp_BSV.Size = new Size(120, 32);
            buttonHelp_BSV.Text = "Помощь";
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 331);
            Controls.Add(labelTask_BSV);
            Controls.Add(groupBoxIn_BSV);
            Controls.Add(groupBoxOut_BSV);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonHelp_BSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 18 | Боровинских С.В.";
            Load += FormMain_Load;
            groupBoxIn_BSV.ResumeLayout(false);
            groupBoxOut_BSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_BSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BSV).EndInit();
            ResumeLayout(false);
        }

        private Label labelTask_BSV;
        private GroupBox groupBoxIn_BSV;
        private DataGridView dataGridViewIn_BSV;
        private GroupBox groupBoxOut_BSV;
        private DataGridView dataGridViewOut_BSV;
        private Button buttonDone_BSV;
        private Button buttonHelp_BSV;
    }
}
