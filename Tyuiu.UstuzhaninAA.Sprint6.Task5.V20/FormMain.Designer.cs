namespace Tyuiu.UstuzhaninAA.Sprint6.Task5.V20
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
            this.groupBoxOutput_UAA = new System.Windows.Forms.GroupBox();
            this.dataGridViewNums_UAA = new System.Windows.Forms.DataGridView();
            this.ColumnIndex_UAA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnValue_UAA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxChart_UAA = new System.Windows.Forms.GroupBox();
            this.pictureBoxChart_UAA = new System.Windows.Forms.PictureBox();
            this.buttonDone_UAA = new System.Windows.Forms.Button();
            this.buttonOpenFile_UAA = new System.Windows.Forms.Button();
            this.buttonHelp_UAA = new System.Windows.Forms.Button();
            this.groupBoxCondition_UAA.SuspendLayout();
            this.groupBoxOutput_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums_UAA)).BeginInit();
            this.groupBoxChart_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxChart_UAA)).BeginInit();
            this.SuspendLayout();

            // groupBoxCondition_UAA
            this.groupBoxCondition_UAA.Controls.Add(this.labelCondition_UAA);
            this.groupBoxCondition_UAA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_UAA.Name = "groupBoxCondition_UAA";
            this.groupBoxCondition_UAA.Size = new System.Drawing.Size(660, 75);
            this.groupBoxCondition_UAA.TabIndex = 0;
            this.groupBoxCondition_UAA.TabStop = false;
            this.groupBoxCondition_UAA.Text = "Условие";

            // labelCondition_UAA
            this.labelCondition_UAA.AutoSize = true;
            this.labelCondition_UAA.Location = new System.Drawing.Point(10, 22);
            this.labelCondition_UAA.Name = "labelCondition_UAA";
            this.labelCondition_UAA.Size = new System.Drawing.Size(630, 30);
            this.labelCondition_UAA.TabIndex = 0;
            this.labelCondition_UAA.Text = "Прочитать данные из файла InPutFileTask5V20.txt. Вывести в DataGridView все числа, кратные 2.\r\nПостроить диаграмму по этим значениям. Вещественные значения округлить до трёх знаков.";

            // groupBoxOutput_UAA
            this.groupBoxOutput_UAA.Controls.Add(this.dataGridViewNums_UAA);
            this.groupBoxOutput_UAA.Location = new System.Drawing.Point(12, 95);
            this.groupBoxOutput_UAA.Name = "groupBoxOutput_UAA";
            this.groupBoxOutput_UAA.Size = new System.Drawing.Size(260, 260);
            this.groupBoxOutput_UAA.TabIndex = 1;
            this.groupBoxOutput_UAA.TabStop = false;
            this.groupBoxOutput_UAA.Text = "Вывод данных";

            // dataGridViewNums_UAA
            this.dataGridViewNums_UAA.AllowUserToAddRows = false;
            this.dataGridViewNums_UAA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNums_UAA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnIndex_UAA,
            this.ColumnValue_UAA});
            this.dataGridViewNums_UAA.Location = new System.Drawing.Point(10, 22);
            this.dataGridViewNums_UAA.Name = "dataGridViewNums_UAA";
            this.dataGridViewNums_UAA.ReadOnly = true;
            this.dataGridViewNums_UAA.RowHeadersVisible = false;
            this.dataGridViewNums_UAA.Size = new System.Drawing.Size(240, 228);
            this.dataGridViewNums_UAA.TabIndex = 0;

            // ColumnIndex_UAA
            this.ColumnIndex_UAA.HeaderText = "Индекс";
            this.ColumnIndex_UAA.Name = "ColumnIndex_UAA";
            this.ColumnIndex_UAA.ReadOnly = true;
            this.ColumnIndex_UAA.Width = 90;

            // ColumnValue_UAA
            this.ColumnValue_UAA.HeaderText = "Значение";
            this.ColumnValue_UAA.Name = "ColumnValue_UAA";
            this.ColumnValue_UAA.ReadOnly = true;
            this.ColumnValue_UAA.Width = 125;

            // groupBoxChart_UAA
            this.groupBoxChart_UAA.Controls.Add(this.pictureBoxChart_UAA);
            this.groupBoxChart_UAA.Location = new System.Drawing.Point(282, 95);
            this.groupBoxChart_UAA.Name = "groupBoxChart_UAA";
            this.groupBoxChart_UAA.Size = new System.Drawing.Size(390, 260);
            this.groupBoxChart_UAA.TabIndex = 2;
            this.groupBoxChart_UAA.TabStop = false;
            this.groupBoxChart_UAA.Text = "Диаграмма";

            // pictureBoxChart_UAA
            this.pictureBoxChart_UAA.BackColor = System.Drawing.Color.White;
            this.pictureBoxChart_UAA.Location = new System.Drawing.Point(10, 22);
            this.pictureBoxChart_UAA.Name = "pictureBoxChart_UAA";
            this.pictureBoxChart_UAA.Size = new System.Drawing.Size(370, 228);
            this.pictureBoxChart_UAA.TabIndex = 0;
            this.pictureBoxChart_UAA.TabStop = false;
            this.pictureBoxChart_UAA.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxChart_UAA_Paint);

            // buttonDone_UAA
            this.buttonDone_UAA.Location = new System.Drawing.Point(12, 365);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(260, 40);
            this.buttonDone_UAA.TabIndex = 3;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonOpenFile_UAA
            this.buttonOpenFile_UAA.Location = new System.Drawing.Point(282, 365);
            this.buttonOpenFile_UAA.Name = "buttonOpenFile_UAA";
            this.buttonOpenFile_UAA.Size = new System.Drawing.Size(230, 40);
            this.buttonOpenFile_UAA.TabIndex = 4;
            this.buttonOpenFile_UAA.Text = "Открыть файл";
            this.buttonOpenFile_UAA.UseVisualStyleBackColor = true;
            this.buttonOpenFile_UAA.Click += new System.EventHandler(this.buttonOpenFile_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(522, 365);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(150, 40);
            this.buttonHelp_UAA.TabIndex = 5;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 417);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonOpenFile_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.groupBoxChart_UAA);
            this.Controls.Add(this.groupBoxOutput_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #5 | Вариант 20 | Устюжанин А. А.";
            this.groupBoxCondition_UAA.ResumeLayout(false);
            this.groupBoxCondition_UAA.PerformLayout();
            this.groupBoxOutput_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums_UAA)).EndInit();
            this.groupBoxChart_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxChart_UAA)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxCondition_UAA;
        private System.Windows.Forms.Label labelCondition_UAA;
        private System.Windows.Forms.GroupBox groupBoxOutput_UAA;
        private System.Windows.Forms.DataGridView dataGridViewNums_UAA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnIndex_UAA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnValue_UAA;
        private System.Windows.Forms.GroupBox groupBoxChart_UAA;
        private System.Windows.Forms.PictureBox pictureBoxChart_UAA;
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonOpenFile_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
    }
}
