namespace Tyuiu.UstuzhaninAA.Sprint6.Task4.V28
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
            this.groupBoxInput_UAA = new System.Windows.Forms.GroupBox();
            this.textBoxStopStep_UAA = new System.Windows.Forms.TextBox();
            this.labelStopStep_UAA = new System.Windows.Forms.Label();
            this.textBoxStartStep_UAA = new System.Windows.Forms.TextBox();
            this.labelStartStep_UAA = new System.Windows.Forms.Label();
            this.groupBoxOutput_UAA = new System.Windows.Forms.GroupBox();
            this.textBoxResult_UAA = new System.Windows.Forms.TextBox();
            this.groupBoxGraph_UAA = new System.Windows.Forms.GroupBox();
            this.pictureBoxGraph_UAA = new System.Windows.Forms.PictureBox();
            this.buttonDone_UAA = new System.Windows.Forms.Button();
            this.buttonSave_UAA = new System.Windows.Forms.Button();
            this.buttonHelp_UAA = new System.Windows.Forms.Button();
            this.groupBoxCondition_UAA.SuspendLayout();
            this.groupBoxInput_UAA.SuspendLayout();
            this.groupBoxOutput_UAA.SuspendLayout();
            this.groupBoxGraph_UAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGraph_UAA)).BeginInit();
            this.SuspendLayout();

            // groupBoxCondition_UAA
            this.groupBoxCondition_UAA.Controls.Add(this.labelCondition_UAA);
            this.groupBoxCondition_UAA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_UAA.Name = "groupBoxCondition_UAA";
            this.groupBoxCondition_UAA.Size = new System.Drawing.Size(740, 75);
            this.groupBoxCondition_UAA.TabIndex = 0;
            this.groupBoxCondition_UAA.TabStop = false;
            this.groupBoxCondition_UAA.Text = "Условие";

            // labelCondition_UAA
            this.labelCondition_UAA.AutoSize = true;
            this.labelCondition_UAA.Location = new System.Drawing.Point(10, 22);
            this.labelCondition_UAA.Name = "labelCondition_UAA";
            this.labelCondition_UAA.Size = new System.Drawing.Size(700, 30);
            this.labelCondition_UAA.TabIndex = 0;
            this.labelCondition_UAA.Text = "Табулировать функцию F(x) = cos(2x) + sin(x)/(x + 2.5) + 2x на диапазоне [-5; 5] с шагом 1.\r\nВывести в TextBox, построить график и сохранить в файл OutPutFileTask4V28.txt.";

            // groupBoxInput_UAA
            this.groupBoxInput_UAA.Controls.Add(this.textBoxStopStep_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.labelStopStep_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.textBoxStartStep_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.labelStartStep_UAA);
            this.groupBoxInput_UAA.Location = new System.Drawing.Point(12, 95);
            this.groupBoxInput_UAA.Name = "groupBoxInput_UAA";
            this.groupBoxInput_UAA.Size = new System.Drawing.Size(210, 115);
            this.groupBoxInput_UAA.TabIndex = 1;
            this.groupBoxInput_UAA.TabStop = false;
            this.groupBoxInput_UAA.Text = "Ввод данных";

            // labelStartStep_UAA
            this.labelStartStep_UAA.AutoSize = true;
            this.labelStartStep_UAA.Location = new System.Drawing.Point(10, 30);
            this.labelStartStep_UAA.Name = "labelStartStep_UAA";
            this.labelStartStep_UAA.Size = new System.Drawing.Size(80, 15);
            this.labelStartStep_UAA.TabIndex = 0;
            this.labelStartStep_UAA.Text = "Старт шага:";

            // textBoxStartStep_UAA
            this.textBoxStartStep_UAA.Location = new System.Drawing.Point(105, 27);
            this.textBoxStartStep_UAA.Name = "textBoxStartStep_UAA";
            this.textBoxStartStep_UAA.Size = new System.Drawing.Size(90, 23);
            this.textBoxStartStep_UAA.TabIndex = 1;
            this.textBoxStartStep_UAA.Text = "-5";

            // labelStopStep_UAA
            this.labelStopStep_UAA.AutoSize = true;
            this.labelStopStep_UAA.Location = new System.Drawing.Point(10, 70);
            this.labelStopStep_UAA.Name = "labelStopStep_UAA";
            this.labelStopStep_UAA.Size = new System.Drawing.Size(80, 15);
            this.labelStopStep_UAA.TabIndex = 2;
            this.labelStopStep_UAA.Text = "Конец шага:";

            // textBoxStopStep_UAA
            this.textBoxStopStep_UAA.Location = new System.Drawing.Point(105, 67);
            this.textBoxStopStep_UAA.Name = "textBoxStopStep_UAA";
            this.textBoxStopStep_UAA.Size = new System.Drawing.Size(90, 23);
            this.textBoxStopStep_UAA.TabIndex = 3;
            this.textBoxStopStep_UAA.Text = "5";

            // buttonDone_UAA
            this.buttonDone_UAA.Location = new System.Drawing.Point(12, 220);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(210, 40);
            this.buttonDone_UAA.TabIndex = 2;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonSave_UAA
            this.buttonSave_UAA.Location = new System.Drawing.Point(12, 270);
            this.buttonSave_UAA.Name = "buttonSave_UAA";
            this.buttonSave_UAA.Size = new System.Drawing.Size(210, 40);
            this.buttonSave_UAA.TabIndex = 3;
            this.buttonSave_UAA.Text = "Сохранить";
            this.buttonSave_UAA.UseVisualStyleBackColor = true;
            this.buttonSave_UAA.Click += new System.EventHandler(this.buttonSave_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(12, 320);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(210, 40);
            this.buttonHelp_UAA.TabIndex = 4;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // groupBoxOutput_UAA
            this.groupBoxOutput_UAA.Controls.Add(this.textBoxResult_UAA);
            this.groupBoxOutput_UAA.Location = new System.Drawing.Point(232, 95);
            this.groupBoxOutput_UAA.Name = "groupBoxOutput_UAA";
            this.groupBoxOutput_UAA.Size = new System.Drawing.Size(230, 265);
            this.groupBoxOutput_UAA.TabIndex = 5;
            this.groupBoxOutput_UAA.TabStop = false;
            this.groupBoxOutput_UAA.Text = "Вывод данных";

            // textBoxResult_UAA
            this.textBoxResult_UAA.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.textBoxResult_UAA.Location = new System.Drawing.Point(10, 22);
            this.textBoxResult_UAA.Multiline = true;
            this.textBoxResult_UAA.Name = "textBoxResult_UAA";
            this.textBoxResult_UAA.ReadOnly = true;
            this.textBoxResult_UAA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_UAA.Size = new System.Drawing.Size(210, 233);
            this.textBoxResult_UAA.TabIndex = 0;

            // groupBoxGraph_UAA
            this.groupBoxGraph_UAA.Controls.Add(this.pictureBoxGraph_UAA);
            this.groupBoxGraph_UAA.Location = new System.Drawing.Point(472, 95);
            this.groupBoxGraph_UAA.Name = "groupBoxGraph_UAA";
            this.groupBoxGraph_UAA.Size = new System.Drawing.Size(280, 265);
            this.groupBoxGraph_UAA.TabIndex = 6;
            this.groupBoxGraph_UAA.TabStop = false;
            this.groupBoxGraph_UAA.Text = "График функции";

            // pictureBoxGraph_UAA
            this.pictureBoxGraph_UAA.BackColor = System.Drawing.Color.White;
            this.pictureBoxGraph_UAA.Location = new System.Drawing.Point(10, 22);
            this.pictureBoxGraph_UAA.Name = "pictureBoxGraph_UAA";
            this.pictureBoxGraph_UAA.Size = new System.Drawing.Size(260, 233);
            this.pictureBoxGraph_UAA.TabIndex = 0;
            this.pictureBoxGraph_UAA.TabStop = false;
            this.pictureBoxGraph_UAA.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxGraph_UAA_Paint);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(764, 372);
            this.Controls.Add(this.groupBoxGraph_UAA);
            this.Controls.Add(this.groupBoxOutput_UAA);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonSave_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.groupBoxInput_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #4 | Вариант 28 | Устюжанин А. А.";
            this.groupBoxCondition_UAA.ResumeLayout(false);
            this.groupBoxCondition_UAA.PerformLayout();
            this.groupBoxInput_UAA.ResumeLayout(false);
            this.groupBoxInput_UAA.PerformLayout();
            this.groupBoxOutput_UAA.ResumeLayout(false);
            this.groupBoxOutput_UAA.PerformLayout();
            this.groupBoxGraph_UAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGraph_UAA)).EndInit();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.GroupBox groupBoxCondition_UAA;
        private System.Windows.Forms.Label labelCondition_UAA;
        private System.Windows.Forms.GroupBox groupBoxInput_UAA;
        private System.Windows.Forms.TextBox textBoxStopStep_UAA;
        private System.Windows.Forms.Label labelStopStep_UAA;
        private System.Windows.Forms.TextBox textBoxStartStep_UAA;
        private System.Windows.Forms.Label labelStartStep_UAA;
        private System.Windows.Forms.GroupBox groupBoxOutput_UAA;
        private System.Windows.Forms.TextBox textBoxResult_UAA;
        private System.Windows.Forms.GroupBox groupBoxGraph_UAA;
        private System.Windows.Forms.PictureBox pictureBoxGraph_UAA;
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonSave_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
    }
}