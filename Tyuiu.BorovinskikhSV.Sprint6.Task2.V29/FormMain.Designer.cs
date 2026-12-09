namespace Tyuiu.BorovinskikhSV.Sprint6.Task2.V29
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelCondition_BSV = new System.Windows.Forms.Label();
            this.labelTask_BSV = new System.Windows.Forms.Label();
            this.labelInput_BSV = new System.Windows.Forms.Label();
            this.labelStart_BSV = new System.Windows.Forms.Label();
            this.textBoxStart_BSV = new System.Windows.Forms.TextBox();
            this.labelStop_BSV = new System.Windows.Forms.Label();
            this.textBoxStop_BSV = new System.Windows.Forms.TextBox();
            this.labelOutput_BSV = new System.Windows.Forms.Label();
            this.dataGridViewResult_BSV = new System.Windows.Forms.DataGridView();
            this.buttonHelp_BSV = new System.Windows.Forms.Button();
            this.buttonDone_BSV = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_BSV)).BeginInit();
            this.SuspendLayout();

            this.labelCondition_BSV.AutoSize = true;
            this.labelCondition_BSV.Location = new System.Drawing.Point(20, 15);
            this.labelCondition_BSV.Text = "Условие";

            this.labelTask_BSV.Location = new System.Drawing.Point(20, 40);
            this.labelTask_BSV.Size = new System.Drawing.Size(520, 60);
            this.labelTask_BSV.Text = "Произвести табулирование F(x) = (2cos(x) + 2) / (2x - 1) + cos(x) - 5x + 3 на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Округлить до двух знаков.";

            this.labelInput_BSV.AutoSize = true;
            this.labelInput_BSV.Location = new System.Drawing.Point(20, 110);
            this.labelInput_BSV.Text = "Ввод данных";

            this.labelStart_BSV.AutoSize = true;
            this.labelStart_BSV.Location = new System.Drawing.Point(20, 140);
            this.labelStart_BSV.Text = "Начало диапазона:";

            this.textBoxStart_BSV.Location = new System.Drawing.Point(170, 137);
            this.textBoxStart_BSV.Size = new System.Drawing.Size(80, 22);
            this.textBoxStart_BSV.Text = "-5";

            this.labelStop_BSV.AutoSize = true;
            this.labelStop_BSV.Location = new System.Drawing.Point(20, 175);
            this.labelStop_BSV.Text = "Конец диапазона:";

            this.textBoxStop_BSV.Location = new System.Drawing.Point(170, 172);
            this.textBoxStop_BSV.Size = new System.Drawing.Size(80, 22);
            this.textBoxStop_BSV.Text = "5";

            this.labelOutput_BSV.AutoSize = true;
            this.labelOutput_BSV.Location = new System.Drawing.Point(300, 110);
            this.labelOutput_BSV.Text = "Вывод данных";

            this.dataGridViewResult_BSV.AllowUserToAddRows = false;
            this.dataGridViewResult_BSV.AllowUserToDeleteRows = false;
            this.dataGridViewResult_BSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult_BSV.Location = new System.Drawing.Point(300, 137);
            this.dataGridViewResult_BSV.ReadOnly = true;
            this.dataGridViewResult_BSV.RowHeadersVisible = false;
            this.dataGridViewResult_BSV.Size = new System.Drawing.Size(240, 200);

            this.buttonHelp_BSV.Location = new System.Drawing.Point(20, 250);
            this.buttonHelp_BSV.Size = new System.Drawing.Size(40, 30);
            this.buttonHelp_BSV.Text = "?";
            this.buttonHelp_BSV.Click += new System.EventHandler(this.buttonHelp_BSV_Click);

            this.buttonDone_BSV.Location = new System.Drawing.Point(70, 250);
            this.buttonDone_BSV.Size = new System.Drawing.Size(180, 30);
            this.buttonDone_BSV.Text = "Выполнить";
            this.buttonDone_BSV.Click += new System.EventHandler(this.buttonDone_BSV_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 360);
            this.Controls.Add(this.labelCondition_BSV);
            this.Controls.Add(this.labelTask_BSV);
            this.Controls.Add(this.labelInput_BSV);
            this.Controls.Add(this.labelStart_BSV);
            this.Controls.Add(this.textBoxStart_BSV);
            this.Controls.Add(this.labelStop_BSV);
            this.Controls.Add(this.textBoxStop_BSV);
            this.Controls.Add(this.labelOutput_BSV);
            this.Controls.Add(this.dataGridViewResult_BSV);
            this.Controls.Add(this.buttonHelp_BSV);
            this.Controls.Add(this.buttonDone_BSV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 2 | Вариант 29 | Боровинских С. В.";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_BSV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelCondition_BSV;
        private System.Windows.Forms.Label labelTask_BSV;
        private System.Windows.Forms.Label labelInput_BSV;
        private System.Windows.Forms.Label labelStart_BSV;
        private System.Windows.Forms.TextBox textBoxStart_BSV;
        private System.Windows.Forms.Label labelStop_BSV;
        private System.Windows.Forms.TextBox textBoxStop_BSV;
        private System.Windows.Forms.Label labelOutput_BSV;
        private System.Windows.Forms.DataGridView dataGridViewResult_BSV;
        private System.Windows.Forms.Button buttonHelp_BSV;
        private System.Windows.Forms.Button buttonDone_BSV;
    }
}
