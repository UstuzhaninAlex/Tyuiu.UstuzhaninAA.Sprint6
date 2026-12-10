namespace Tyuiu.UstuzhaninAA.Sprint6.Task7.V8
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
            this.groupBoxCondition_UAA = new System.Windows.Forms.GroupBox();
            this.labelCondition_UAA = new System.Windows.Forms.Label();
            this.groupBoxIn_UAA = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn_UAA = new System.Windows.Forms.DataGridView();
            this.groupBoxOut_UAA = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut_UAA = new System.Windows.Forms.DataGridView();
            this.buttonOpenFile_UAA = new System.Windows.Forms.Button();
            this.buttonDone_UAA = new System.Windows.Forms.Button();
            this.buttonSaveFile_UAA = new System.Windows.Forms.Button();
            this.buttonHelp_UAA = new System.Windows.Forms.Button();
            this.openFileDialogTask_UAA = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialogMatrix_UAA = new System.Windows.Forms.SaveFileDialog();
            this.groupBoxCondition_UAA.SuspendLayout();
            this.groupBoxIn_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_UAA)).BeginInit();
            this.groupBoxOut_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_UAA)).BeginInit();
            this.SuspendLayout();

            // groupBoxCondition_UAA
            this.groupBoxCondition_UAA.Controls.Add(this.labelCondition_UAA);
            this.groupBoxCondition_UAA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_UAA.Name = "groupBoxCondition_UAA";
            this.groupBoxCondition_UAA.Size = new System.Drawing.Size(780, 75);
            this.groupBoxCondition_UAA.TabIndex = 0;
            this.groupBoxCondition_UAA.TabStop = false;
            this.groupBoxCondition_UAA.Text = "Условие";

            // labelCondition_UAA
            this.labelCondition_UAA.AutoSize = true;
            this.labelCondition_UAA.Location = new System.Drawing.Point(10, 22);
            this.labelCondition_UAA.Name = "labelCondition_UAA";
            this.labelCondition_UAA.Size = new System.Drawing.Size(750, 30);
            this.labelCondition_UAA.TabIndex = 0;
            this.labelCondition_UAA.Text = "Загрузить файл InPutFileTask7V8.csv через openFileDialog в dataGridViewIn. Изменить в восьмом столбце значения,\r\nне равные 5, на -1. Вывести в dataGridViewOut и сохранить в файл OutPutFileTask7.csv через saveFileDialog.";

            // groupBoxIn_UAA
            this.groupBoxIn_UAA.Controls.Add(this.dataGridViewIn_UAA);
            this.groupBoxIn_UAA.Location = new System.Drawing.Point(12, 95);
            this.groupBoxIn_UAA.Name = "groupBoxIn_UAA";
            this.groupBoxIn_UAA.Size = new System.Drawing.Size(380, 280);
            this.groupBoxIn_UAA.TabIndex = 1;
            this.groupBoxIn_UAA.TabStop = false;
            this.groupBoxIn_UAA.Text = "Ввод данных";

            // dataGridViewIn_UAA
            this.dataGridViewIn_UAA.AllowUserToAddRows = false;
            this.dataGridViewIn_UAA.AllowUserToDeleteRows = false;
            this.dataGridViewIn_UAA.ColumnHeadersVisible = false;
            this.dataGridViewIn_UAA.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewIn_UAA.Name = "dataGridViewIn_UAA";
            this.dataGridViewIn_UAA.ReadOnly = true;
            this.dataGridViewIn_UAA.RowHeadersVisible = false;
            this.dataGridViewIn_UAA.Size = new System.Drawing.Size(360, 248);
            this.dataGridViewIn_UAA.TabIndex = 0;

            // groupBoxOut_UAA
            this.groupBoxOut_UAA.Controls.Add(this.dataGridViewOut_UAA);
            this.groupBoxOut_UAA.Location = new System.Drawing.Point(412, 95);
            this.groupBoxOut_UAA.Name = "groupBoxOut_UAA";
            this.groupBoxOut_UAA.Size = new System.Drawing.Size(380, 280);
            this.groupBoxOut_UAA.TabIndex = 2;
            this.groupBoxOut_UAA.TabStop = false;
            this.groupBoxOut_UAA.Text = "Вывод данных";

            // dataGridViewOut_UAA
            this.dataGridViewOut_UAA.AllowUserToAddRows = false;
            this.dataGridViewOut_UAA.AllowUserToDeleteRows = false;
            this.dataGridViewOut_UAA.ColumnHeadersVisible = false;
            this.dataGridViewOut_UAA.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewOut_UAA.Name = "dataGridViewOut_UAA";
            this.dataGridViewOut_UAA.ReadOnly = true;
            this.dataGridViewOut_UAA.RowHeadersVisible = false;
            this.dataGridViewOut_UAA.Size = new System.Drawing.Size(360, 248);
            this.dataGridViewOut_UAA.TabIndex = 0;

            // buttonOpenFile_UAA
            this.buttonOpenFile_UAA.Location = new System.Drawing.Point(12, 385);
            this.buttonOpenFile_UAA.Name = "buttonOpenFile_UAA";
            this.buttonOpenFile_UAA.Size = new System.Drawing.Size(185, 40);
            this.buttonOpenFile_UAA.TabIndex = 3;
            this.buttonOpenFile_UAA.Text = "Открыть файл";
            this.buttonOpenFile_UAA.UseVisualStyleBackColor = true;
            this.buttonOpenFile_UAA.Click += new System.EventHandler(this.buttonOpenFile_UAA_Click);

            // buttonDone_UAA
            this.buttonDone_UAA.Enabled = false;
            this.buttonDone_UAA.Location = new System.Drawing.Point(207, 385);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(185, 40);
            this.buttonDone_UAA.TabIndex = 4;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonSaveFile_UAA
            this.buttonSaveFile_UAA.Enabled = false;
            this.buttonSaveFile_UAA.Location = new System.Drawing.Point(412, 385);
            this.buttonSaveFile_UAA.Name = "buttonSaveFile_UAA";
            this.buttonSaveFile_UAA.Size = new System.Drawing.Size(185, 40);
            this.buttonSaveFile_UAA.TabIndex = 5;
            this.buttonSaveFile_UAA.Text = "Сохранить в файл";
            this.buttonSaveFile_UAA.UseVisualStyleBackColor = true;
            this.buttonSaveFile_UAA.Click += new System.EventHandler(this.buttonSaveFile_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(607, 385);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(185, 40);
            this.buttonHelp_UAA.TabIndex = 6;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 437);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonSaveFile_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.buttonOpenFile_UAA);
            this.Controls.Add(this.groupBoxOut_UAA);
            this.Controls.Add(this.groupBoxIn_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #7 | Вариант 8 | Устюжанин А. А.";
            this.groupBoxCondition_UAA.ResumeLayout(false);
            this.groupBoxCondition_UAA.PerformLayout();
            this.groupBoxIn_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_UAA)).EndInit();
            this.groupBoxOut_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_UAA)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxCondition_UAA;
        private System.Windows.Forms.Label labelCondition_UAA;
        private System.Windows.Forms.GroupBox groupBoxIn_UAA;
        private System.Windows.Forms.DataGridView dataGridViewIn_UAA;
        private System.Windows.Forms.GroupBox groupBoxOut_UAA;
        private System.Windows.Forms.DataGridView dataGridViewOut_UAA;
        private System.Windows.Forms.Button buttonOpenFile_UAA;
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonSaveFile_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_UAA;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix_UAA;
    }
}
