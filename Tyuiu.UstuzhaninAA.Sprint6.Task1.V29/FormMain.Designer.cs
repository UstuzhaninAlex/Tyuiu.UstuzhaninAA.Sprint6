namespace Tyuiu.UstuzhaninAA.Sprint6.Task1.V29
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
            this.buttonDone_UAA = new System.Windows.Forms.Button();
            this.buttonHelp_UAA = new System.Windows.Forms.Button();
            this.groupBoxCondition_UAA.SuspendLayout();
            this.groupBoxInput_UAA.SuspendLayout();
            this.groupBoxOutput_UAA.SuspendLayout();
            this.SuspendLayout();

            // groupBoxCondition_UAA
            this.groupBoxCondition_UAA.Controls.Add(this.labelCondition_UAA);
            this.groupBoxCondition_UAA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_UAA.Name = "groupBoxCondition_UAA";
            this.groupBoxCondition_UAA.Size = new System.Drawing.Size(560, 80);
            this.groupBoxCondition_UAA.TabIndex = 0;
            this.groupBoxCondition_UAA.TabStop = false;
            this.groupBoxCondition_UAA.Text = "Условие";

            // labelCondition_UAA
            this.labelCondition_UAA.AutoSize = true;
            this.labelCondition_UAA.Location = new System.Drawing.Point(10, 22);
            this.labelCondition_UAA.Name = "labelCondition_UAA";
            this.labelCondition_UAA.Size = new System.Drawing.Size(530, 30);
            this.labelCondition_UAA.TabIndex = 0;
            this.labelCondition_UAA.Text = "Табулировать функцию F(x) = cos(x)/(x + 1) - cos(x) * 1.3 + 3x на диапазоне [-5; 5] с шагом 1.\r\nПроизвести проверку деления на ноль. Округлить до двух знаков после запятой.";

            // groupBoxInput_UAA
            this.groupBoxInput_UAA.Controls.Add(this.textBoxStopStep_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.labelStopStep_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.textBoxStartStep_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.labelStartStep_UAA);
            this.groupBoxInput_UAA.Location = new System.Drawing.Point(12, 100);
            this.groupBoxInput_UAA.Name = "groupBoxInput_UAA";
            this.groupBoxInput_UAA.Size = new System.Drawing.Size(250, 120);
            this.groupBoxInput_UAA.TabIndex = 1;
            this.groupBoxInput_UAA.TabStop = false;
            this.groupBoxInput_UAA.Text = "Ввод данных";

            // labelStartStep_UAA
            this.labelStartStep_UAA.AutoSize = true;
            this.labelStartStep_UAA.Location = new System.Drawing.Point(10, 32);
            this.labelStartStep_UAA.Name = "labelStartStep_UAA";
            this.labelStartStep_UAA.Size = new System.Drawing.Size(90, 15);
            this.labelStartStep_UAA.TabIndex = 0;
            this.labelStartStep_UAA.Text = "Старт шага:";

            // textBoxStartStep_UAA
            this.textBoxStartStep_UAA.Location = new System.Drawing.Point(120, 29);
            this.textBoxStartStep_UAA.Name = "textBoxStartStep_UAA";
            this.textBoxStartStep_UAA.Size = new System.Drawing.Size(110, 23);
            this.textBoxStartStep_UAA.TabIndex = 1;
            this.textBoxStartStep_UAA.Text = "-5";

            // labelStopStep_UAA
            this.labelStopStep_UAA.AutoSize = true;
            this.labelStopStep_UAA.Location = new System.Drawing.Point(10, 72);
            this.labelStopStep_UAA.Name = "labelStopStep_UAA";
            this.labelStopStep_UAA.Size = new System.Drawing.Size(90, 15);
            this.labelStopStep_UAA.TabIndex = 2;
            this.labelStopStep_UAA.Text = "Конец шага:";

            // textBoxStopStep_UAA
            this.textBoxStopStep_UAA.Location = new System.Drawing.Point(120, 69);
            this.textBoxStopStep_UAA.Name = "textBoxStopStep_UAA";
            this.textBoxStopStep_UAA.Size = new System.Drawing.Size(110, 23);
            this.textBoxStopStep_UAA.TabIndex = 3;
            this.textBoxStopStep_UAA.Text = "5";

            // groupBoxOutput_UAA
            this.groupBoxOutput_UAA.Controls.Add(this.textBoxResult_UAA);
            this.groupBoxOutput_UAA.Location = new System.Drawing.Point(272, 100);
            this.groupBoxOutput_UAA.Name = "groupBoxOutput_UAA";
            this.groupBoxOutput_UAA.Size = new System.Drawing.Size(300, 260);
            this.groupBoxOutput_UAA.TabIndex = 2;
            this.groupBoxOutput_UAA.TabStop = false;
            this.groupBoxOutput_UAA.Text = "Вывод данных";

            // textBoxResult_UAA
            this.textBoxResult_UAA.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxResult_UAA.Location = new System.Drawing.Point(10, 22);
            this.textBoxResult_UAA.Multiline = true;
            this.textBoxResult_UAA.Name = "textBoxResult_UAA";
            this.textBoxResult_UAA.ReadOnly = true;
            this.textBoxResult_UAA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_UAA.Size = new System.Drawing.Size(280, 228);
            this.textBoxResult_UAA.TabIndex = 0;

            // buttonDone_UAA
            this.buttonDone_UAA.Location = new System.Drawing.Point(12, 235);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(250, 45);
            this.buttonDone_UAA.TabIndex = 3;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(12, 295);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(250, 45);
            this.buttonHelp_UAA.TabIndex = 4;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 372);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.groupBoxOutput_UAA);
            this.Controls.Add(this.groupBoxInput_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #1 | Вариант 29 | Устюжанин А. А.";
            this.groupBoxCondition_UAA.ResumeLayout(false);
            this.groupBoxCondition_UAA.PerformLayout();
            this.groupBoxInput_UAA.ResumeLayout(false);
            this.groupBoxInput_UAA.PerformLayout();
            this.groupBoxOutput_UAA.ResumeLayout(false);
            this.groupBoxOutput_UAA.PerformLayout();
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
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
    }
}
