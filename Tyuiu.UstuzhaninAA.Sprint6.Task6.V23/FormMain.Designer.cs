namespace Tyuiu.UstuzhaninAA.Sprint6.Task6.V23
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
            this.textBoxIn_UAA = new System.Windows.Forms.TextBox();
            this.groupBoxOut_UAA = new System.Windows.Forms.GroupBox();
            this.textBoxOut_UAA = new System.Windows.Forms.TextBox();
            this.buttonOpenFile_UAA = new System.Windows.Forms.Button();
            this.buttonDone_UAA = new System.Windows.Forms.Button();
            this.buttonHelp_UAA = new System.Windows.Forms.Button();
            this.openFileDialogTask_UAA = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxCondition_UAA.SuspendLayout();
            this.groupBoxIn_UAA.SuspendLayout();
            this.groupBoxOut_UAA.SuspendLayout();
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
            this.labelCondition_UAA.Text = "Загрузить файл InPutFileTask6V23.txt в textBoxIn через openFileDialog.\r\nВывести слова, в которых встречается буква 's', в результирующую строку и вывести её в textBoxOut.";

            // groupBoxIn_UAA
            this.groupBoxIn_UAA.Controls.Add(this.textBoxIn_UAA);
            this.groupBoxIn_UAA.Location = new System.Drawing.Point(12, 95);
            this.groupBoxIn_UAA.Name = "groupBoxIn_UAA";
            this.groupBoxIn_UAA.Size = new System.Drawing.Size(320, 240);
            this.groupBoxIn_UAA.TabIndex = 1;
            this.groupBoxIn_UAA.TabStop = false;
            this.groupBoxIn_UAA.Text = "Ввод данных";

            // textBoxIn_UAA
            this.textBoxIn_UAA.Location = new System.Drawing.Point(10, 22);
            this.textBoxIn_UAA.Multiline = true;
            this.textBoxIn_UAA.Name = "textBoxIn_UAA";
            this.textBoxIn_UAA.ReadOnly = true;
            this.textBoxIn_UAA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxIn_UAA.Size = new System.Drawing.Size(300, 208);
            this.textBoxIn_UAA.TabIndex = 0;

            // groupBoxOut_UAA
            this.groupBoxOut_UAA.Controls.Add(this.textBoxOut_UAA);
            this.groupBoxOut_UAA.Location = new System.Drawing.Point(352, 95);
            this.groupBoxOut_UAA.Name = "groupBoxOut_UAA";
            this.groupBoxOut_UAA.Size = new System.Drawing.Size(320, 240);
            this.groupBoxOut_UAA.TabIndex = 2;
            this.groupBoxOut_UAA.TabStop = false;
            this.groupBoxOut_UAA.Text = "Вывод данных";

            // textBoxOut_UAA
            this.textBoxOut_UAA.Location = new System.Drawing.Point(10, 22);
            this.textBoxOut_UAA.Multiline = true;
            this.textBoxOut_UAA.Name = "textBoxOut_UAA";
            this.textBoxOut_UAA.ReadOnly = true;
            this.textBoxOut_UAA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOut_UAA.Size = new System.Drawing.Size(300, 208);
            this.textBoxOut_UAA.TabIndex = 0;

            // buttonOpenFile_UAA
            this.buttonOpenFile_UAA.Location = new System.Drawing.Point(12, 345);
            this.buttonOpenFile_UAA.Name = "buttonOpenFile_UAA";
            this.buttonOpenFile_UAA.Size = new System.Drawing.Size(210, 40);
            this.buttonOpenFile_UAA.TabIndex = 3;
            this.buttonOpenFile_UAA.Text = "Открыть файл";
            this.buttonOpenFile_UAA.UseVisualStyleBackColor = true;
            this.buttonOpenFile_UAA.Click += new System.EventHandler(this.buttonOpenFile_UAA_Click);

            // buttonDone_UAA
            this.buttonDone_UAA.Enabled = false;
            this.buttonDone_UAA.Location = new System.Drawing.Point(237, 345);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(210, 40);
            this.buttonDone_UAA.TabIndex = 4;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(462, 345);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(210, 40);
            this.buttonHelp_UAA.TabIndex = 5;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // openFileDialogTask_UAA
            this.openFileDialogTask_UAA.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 397);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.buttonOpenFile_UAA);
            this.Controls.Add(this.groupBoxOut_UAA);
            this.Controls.Add(this.groupBoxIn_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #6 | Вариант 23 | Устюжанин А. А.";
            this.groupBoxCondition_UAA.ResumeLayout(false);
            this.groupBoxCondition_UAA.PerformLayout();
            this.groupBoxIn_UAA.ResumeLayout(false);
            this.groupBoxIn_UAA.PerformLayout();
            this.groupBoxOut_UAA.ResumeLayout(false);
            this.groupBoxOut_UAA.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBoxCondition_UAA;
        private System.Windows.Forms.Label labelCondition_UAA;
        private System.Windows.Forms.GroupBox groupBoxIn_UAA;
        private System.Windows.Forms.TextBox textBoxIn_UAA;
        private System.Windows.Forms.GroupBox groupBoxOut_UAA;
        private System.Windows.Forms.TextBox textBoxOut_UAA;
        private System.Windows.Forms.Button buttonOpenFile_UAA;
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_UAA;
    }
}
