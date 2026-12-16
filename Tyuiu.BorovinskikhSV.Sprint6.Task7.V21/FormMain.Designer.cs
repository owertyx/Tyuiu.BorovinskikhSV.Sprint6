using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.BorovinskikhSV.Sprint6.Task7.V21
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop_BSV = new System.Windows.Forms.Panel();
            this.groupBoxTask_BSV = new System.Windows.Forms.GroupBox();
            this.labelTask_BSV = new System.Windows.Forms.Label();
            this.buttonOpen_BSV = new System.Windows.Forms.Button();
            this.buttonSave_BSV = new System.Windows.Forms.Button();
            this.buttonInfo_BSV = new System.Windows.Forms.Button();
            this.groupBoxIn_BSV = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn_BSV = new System.Windows.Forms.DataGridView();
            this.splitter_BSV = new System.Windows.Forms.Splitter();
            this.groupBoxOut_BSV = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut_BSV = new System.Windows.Forms.DataGridView();
            this.openFileDialog_BSV = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog_BSV = new System.Windows.Forms.SaveFileDialog();
            this.panelTop_BSV.SuspendLayout();
            this.groupBoxTask_BSV.SuspendLayout();
            this.groupBoxIn_BSV.SuspendLayout();
            this.groupBoxOut_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_BSV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_BSV)).BeginInit();
            this.SuspendLayout();

            // 
            // panelTop_BSV
            // 
            this.panelTop_BSV.Controls.Add(this.groupBoxTask_BSV);
            this.panelTop_BSV.Controls.Add(this.buttonOpen_BSV);
            this.panelTop_BSV.Controls.Add(this.buttonSave_BSV);
            this.panelTop_BSV.Controls.Add(this.buttonInfo_BSV);
            this.panelTop_BSV.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop_BSV.Name = "panelTop_BSV";
            this.panelTop_BSV.Size = new System.Drawing.Size(900, 150);

            // 
            // groupBoxTask_BSV
            // 
            this.groupBoxTask_BSV.Controls.Add(this.labelTask_BSV);
            this.groupBoxTask_BSV.Location = new System.Drawing.Point(12, 8);
            this.groupBoxTask_BSV.Name = "groupBoxTask_BSV";
            this.groupBoxTask_BSV.Size = new System.Drawing.Size(876, 80);
            this.groupBoxTask_BSV.TabStop = false;
            this.groupBoxTask_BSV.Text = "Условие";

            // 
            // labelTask_BSV
            // 
            this.labelTask_BSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTask_BSV.Name = "labelTask_BSV";
            this.labelTask_BSV.Text = "Загрузить матрицу из файла InPutFileTask7V21.csv. Изменить в восьмом столбце значения, не равные 5, на -1. Результат сохранить в файл OutPutFileTask7.csv.";

            // 
            // buttonOpen_BSV
            // 
            this.buttonOpen_BSV.Location = new System.Drawing.Point(12, 100);
            this.buttonOpen_BSV.Name = "buttonOpen_BSV";
            this.buttonOpen_BSV.Size = new System.Drawing.Size(150, 38);
            this.buttonOpen_BSV.Text = "Открыть файл";
            this.buttonOpen_BSV.UseVisualStyleBackColor = true;
            this.buttonOpen_BSV.Click += new System.EventHandler(this.buttonOpen_BSV_Click);

            // 
            // buttonSave_BSV
            // 
            this.buttonSave_BSV.Enabled = false;
            this.buttonSave_BSV.Location = new System.Drawing.Point(172, 100);
            this.buttonSave_BSV.Name = "buttonSave_BSV";
            this.buttonSave_BSV.Size = new System.Drawing.Size(150, 38);
            this.buttonSave_BSV.Text = "Сохранить файл";
            this.buttonSave_BSV.UseVisualStyleBackColor = true;
            this.buttonSave_BSV.Click += new System.EventHandler(this.buttonSave_BSV_Click);

            // 
            // buttonInfo_BSV
            // 
            this.buttonInfo_BSV.Location = new System.Drawing.Point(838, 100);
            this.buttonInfo_BSV.Name = "buttonInfo_BSV";
            this.buttonInfo_BSV.Size = new System.Drawing.Size(50, 38);
            this.buttonInfo_BSV.Text = "?";
            this.buttonInfo_BSV.UseVisualStyleBackColor = true;
            this.buttonInfo_BSV.Click += new System.EventHandler(this.buttonInfo_BSV_Click);

            // 
            // groupBoxIn_BSV
            // 
            this.groupBoxIn_BSV.Controls.Add(this.dataGridViewIn_BSV);
            this.groupBoxIn_BSV.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBoxIn_BSV.Name = "groupBoxIn_BSV";
            this.groupBoxIn_BSV.Size = new System.Drawing.Size(445, 350);
            this.groupBoxIn_BSV.TabStop = false;
            this.groupBoxIn_BSV.Text = "Ввод данных";

            // 
            // dataGridViewIn_BSV
            // 
            this.dataGridViewIn_BSV.AllowUserToAddRows = false;
            this.dataGridViewIn_BSV.ColumnHeadersVisible = false;
            this.dataGridViewIn_BSV.RowHeadersVisible = false;
            this.dataGridViewIn_BSV.ReadOnly = true;
            this.dataGridViewIn_BSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewIn_BSV.Name = "dataGridViewIn_BSV";

            // 
            // splitter_BSV
            // 
            this.splitter_BSV.Name = "splitter_BSV";
            this.splitter_BSV.Size = new System.Drawing.Size(5, 350);
            this.splitter_BSV.TabStop = false;

            // 
            // groupBoxOut_BSV
            // 
            this.groupBoxOut_BSV.Controls.Add(this.dataGridViewOut_BSV);
            this.groupBoxOut_BSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxOut_BSV.Name = "groupBoxOut_BSV";
            this.groupBoxOut_BSV.TabStop = false;
            this.groupBoxOut_BSV.Text = "Вывод данных";

            // 
            // dataGridViewOut_BSV
            // 
            this.dataGridViewOut_BSV.AllowUserToAddRows = false;
            this.dataGridViewOut_BSV.ColumnHeadersVisible = false;
            this.dataGridViewOut_BSV.RowHeadersVisible = false;
            this.dataGridViewOut_BSV.ReadOnly = true;
            this.dataGridViewOut_BSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOut_BSV.Name = "dataGridViewOut_BSV";

            // 
            // openFileDialog_BSV
            // 
            this.openFileDialog_BSV.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            // 
            // saveFileDialog_BSV
            // 
            this.saveFileDialog_BSV.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.groupBoxOut_BSV);
            this.Controls.Add(this.splitter_BSV);
            this.Controls.Add(this.groupBoxIn_BSV);
            this.Controls.Add(this.panelTop_BSV);
            this.MinimumSize = new System.Drawing.Size(916, 539);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Task 7 | Вариант 21 | Боровинских С.В.";

            this.panelTop_BSV.ResumeLayout(false);
            this.groupBoxTask_BSV.ResumeLayout(false);
            this.groupBoxIn_BSV.ResumeLayout(false);
            this.groupBoxOut_BSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_BSV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_BSV)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop_BSV;
        private System.Windows.Forms.GroupBox groupBoxTask_BSV;
        private System.Windows.Forms.Label labelTask_BSV;
        private System.Windows.Forms.Button buttonOpen_BSV;
        private System.Windows.Forms.Button buttonSave_BSV;
        private System.Windows.Forms.Button buttonInfo_BSV;
        private System.Windows.Forms.GroupBox groupBoxIn_BSV;
        private System.Windows.Forms.DataGridView dataGridViewIn_BSV;
        private System.Windows.Forms.Splitter splitter_BSV;
        private System.Windows.Forms.GroupBox groupBoxOut_BSV;
        private System.Windows.Forms.DataGridView dataGridViewOut_BSV;
        private System.Windows.Forms.OpenFileDialog openFileDialog_BSV;
        private System.Windows.Forms.SaveFileDialog saveFileDialog_BSV;
    }
}
