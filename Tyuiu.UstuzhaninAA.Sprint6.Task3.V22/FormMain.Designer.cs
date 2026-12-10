namespace Tyuiu.UstuzhaninAA.Sprint6.Task3.V22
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
            this.groupBoxInMatrix_UAA = new System.Windows.Forms.GroupBox();
            this.dataGridViewInMatrix_UAA = new System.Windows.Forms.DataGridView();
            this.groupBoxOutMatrix_UAA = new System.Windows.Forms.GroupBox();
            this.dataGridViewOutMatrix_UAA = new System.Windows.Forms.DataGridView();
            this.buttonDone_UAA = new System.Windows.Forms.Button();
            this.buttonHelp_UAA = new System.Windows.Forms.Button();
            this.groupBoxCondition_UAA.SuspendLayout();
            this.groupBoxInMatrix_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInMatrix_UAA)).BeginInit();
            this.groupBoxOutMatrix_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOutMatrix_UAA)).BeginInit();
            this.SuspendLayout();

            // groupBoxCondition_UAA
            this.groupBoxCondition_UAA.Controls.Add(this.labelCondition_UAA);
            this.groupBoxCondition_UAA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_UAA.Name = "groupBoxCondition_UAA";
            this.groupBoxCondition_UAA.Size = new System.Drawing.Size(520, 75);
            this.groupBoxCondition_UAA.TabIndex = 0;
            this.groupBoxCondition_UAA.TabStop = false;
            this.groupBoxCondition_UAA.Text = "Условие";

            // labelCondition_UAA
            this.labelCondition_UAA.AutoSize = true;
            this.labelCondition_UAA.Location = new System.Drawing.Point(10, 22);
            this.labelCondition_UAA.Name = "labelCondition_UAA";
            this.labelCondition_UAA.Size = new System.Drawing.Size(480, 30);
            this.labelCondition_UAA.TabIndex = 0;
            this.labelCondition_UAA.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в первой строке на 0.\r\nРезультат вывести в DataGridView.";

            // groupBoxInMatrix_UAA
            this.groupBoxInMatrix_UAA.Controls.Add(this.dataGridViewInMatrix_UAA);
            this.groupBoxInMatrix_UAA.Location = new System.Drawing.Point(12, 95);
            this.groupBoxInMatrix_UAA.Name = "groupBoxInMatrix_UAA";
            this.groupBoxInMatrix_UAA.Size = new System.Drawing.Size(250, 200);
            this.groupBoxInMatrix_UAA.TabIndex = 1;
            this.groupBoxInMatrix_UAA.TabStop = false;
            this.groupBoxInMatrix_UAA.Text = "Исходный массив";

            // dataGridViewInMatrix_UAA
            this.dataGridViewInMatrix_UAA.AllowUserToAddRows = false;
            this.dataGridViewInMatrix_UAA.AllowUserToDeleteRows = false;
            this.dataGridViewInMatrix_UAA.ColumnHeadersVisible = false;
            this.dataGridViewInMatrix_UAA.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewInMatrix_UAA.Name = "dataGridViewInMatrix_UAA";
            this.dataGridViewInMatrix_UAA.ReadOnly = true;
            this.dataGridViewInMatrix_UAA.RowHeadersVisible = false;
            this.dataGridViewInMatrix_UAA.Size = new System.Drawing.Size(220, 160);
            this.dataGridViewInMatrix_UAA.TabIndex = 0;

            // groupBoxOutMatrix_UAA
            this.groupBoxOutMatrix_UAA.Controls.Add(this.dataGridViewOutMatrix_UAA);
            this.groupBoxOutMatrix_UAA.Location = new System.Drawing.Point(282, 95);
            this.groupBoxOutMatrix_UAA.Name = "groupBoxOutMatrix_UAA";
            this.groupBoxOutMatrix_UAA.Size = new System.Drawing.Size(250, 200);
            this.groupBoxOutMatrix_UAA.TabIndex = 2;
            this.groupBoxOutMatrix_UAA.TabStop = false;
            this.groupBoxOutMatrix_UAA.Text = "Результат";

            // dataGridViewOutMatrix_UAA
            this.dataGridViewOutMatrix_UAA.AllowUserToAddRows = false;
            this.dataGridViewOutMatrix_UAA.AllowUserToDeleteRows = false;
            this.dataGridViewOutMatrix_UAA.ColumnHeadersVisible = false;
            this.dataGridViewOutMatrix_UAA.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewOutMatrix_UAA.Name = "dataGridViewOutMatrix_UAA";
            this.dataGridViewOutMatrix_UAA.ReadOnly = true;
            this.dataGridViewOutMatrix_UAA.RowHeadersVisible = false;
            this.dataGridViewOutMatrix_UAA.Size = new System.Drawing.Size(220, 160);
            this.dataGridViewOutMatrix_UAA.TabIndex = 0;

            // buttonDone_UAA
            this.buttonDone_UAA.Location = new System.Drawing.Point(12, 305);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(390, 40);
            this.buttonDone_UAA.TabIndex = 3;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(412, 305);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(120, 40);
            this.buttonHelp_UAA.TabIndex = 4;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 358);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.groupBoxOutMatrix_UAA);
            this.Controls.Add(this.groupBoxInMatrix_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #3 | Вариант 22 | Устюжанин А. А.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.groupBoxCondition_UAA.ResumeLayout(false);
            this.groupBoxCondition_UAA.PerformLayout();
            this.groupBoxInMatrix_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInMatrix_UAA)).EndInit();
            this.groupBoxOutMatrix_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOutMatrix_UAA)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxCondition_UAA;
        private System.Windows.Forms.Label labelCondition_UAA;
        private System.Windows.Forms.GroupBox groupBoxInMatrix_UAA;
        private System.Windows.Forms.DataGridView dataGridViewInMatrix_UAA;
        private System.Windows.Forms.GroupBox groupBoxOutMatrix_UAA;
        private System.Windows.Forms.DataGridView dataGridViewOutMatrix_UAA;
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
    }
}
