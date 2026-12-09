using Tyuiu.BorovinskikhSV.Sprint6.Task0.V20.Lib;

namespace Tyuiu.BorovinskikhSV.Sprint6.Task0.V20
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
            this.labelX_BSV = new System.Windows.Forms.Label();
            this.textBoxX_BSV = new System.Windows.Forms.TextBox();
            this.labelOutput_BSV = new System.Windows.Forms.Label();
            this.labelResult_BSV = new System.Windows.Forms.Label();
            this.textBoxResult_BSV = new System.Windows.Forms.TextBox();
            this.buttonHelp_BSV = new System.Windows.Forms.Button();
            this.buttonDone_BSV = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.labelCondition_BSV.AutoSize = true;
            this.labelCondition_BSV.Location = new System.Drawing.Point(20, 15);
            this.labelCondition_BSV.Text = "Условие";

            this.labelTask_BSV.AutoSize = true;
            this.labelTask_BSV.Location = new System.Drawing.Point(20, 40);
            this.labelTask_BSV.Text = "Вычислить выражение по формуле  y(x) = (3x^4 + 1) / x^3";

            this.labelInput_BSV.AutoSize = true;
            this.labelInput_BSV.Location = new System.Drawing.Point(20, 100);
            this.labelInput_BSV.Text = "Ввод данных";

            this.labelX_BSV.AutoSize = true;
            this.labelX_BSV.Location = new System.Drawing.Point(20, 130);
            this.labelX_BSV.Text = "Переменная X:";

            this.textBoxX_BSV.Location = new System.Drawing.Point(140, 127);
            this.textBoxX_BSV.Size = new System.Drawing.Size(100, 22);
            this.textBoxX_BSV.Text = "3";

            this.labelOutput_BSV.AutoSize = true;
            this.labelOutput_BSV.Location = new System.Drawing.Point(280, 100);
            this.labelOutput_BSV.Text = "Вывод данных";

            this.labelResult_BSV.AutoSize = true;
            this.labelResult_BSV.Location = new System.Drawing.Point(280, 130);
            this.labelResult_BSV.Text = "Результат:";

            this.textBoxResult_BSV.Location = new System.Drawing.Point(370, 127);
            this.textBoxResult_BSV.ReadOnly = true;
            this.textBoxResult_BSV.Size = new System.Drawing.Size(100, 22);

            this.buttonHelp_BSV.Location = new System.Drawing.Point(280, 180);
            this.buttonHelp_BSV.Size = new System.Drawing.Size(40, 30);
            this.buttonHelp_BSV.Text = "?";
            this.buttonHelp_BSV.Click += new System.EventHandler(this.buttonHelp_BSV_Click);

            this.buttonDone_BSV.Location = new System.Drawing.Point(330, 180);
            this.buttonDone_BSV.Size = new System.Drawing.Size(140, 30);
            this.buttonDone_BSV.Text = "Выполнить";
            this.buttonDone_BSV.Click += new System.EventHandler(this.buttonDone_BSV_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 230);
            this.Controls.Add(this.labelCondition_BSV);
            this.Controls.Add(this.labelTask_BSV);
            this.Controls.Add(this.labelInput_BSV);
            this.Controls.Add(this.labelX_BSV);
            this.Controls.Add(this.textBoxX_BSV);
            this.Controls.Add(this.labelOutput_BSV);
            this.Controls.Add(this.labelResult_BSV);
            this.Controls.Add(this.textBoxResult_BSV);
            this.Controls.Add(this.buttonHelp_BSV);
this.Controls.Add(this.buttonDone_BSV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 0 | Вариант 20 | Боровинских С. В.";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelCondition_BSV;
        private System.Windows.Forms.Label labelTask_BSV;
        private System.Windows.Forms.Label labelInput_BSV;
        private System.Windows.Forms.Label labelX_BSV;
        private System.Windows.Forms.TextBox textBoxX_BSV;
        private System.Windows.Forms.Label labelOutput_BSV;
        private System.Windows.Forms.Label labelResult_BSV;
        private System.Windows.Forms.TextBox textBoxResult_BSV;
        private System.Windows.Forms.Button buttonHelp_BSV;
        private System.Windows.Forms.Button buttonDone_BSV;
    }


}
