namespace Tyuiu.UstuzhaninAA.Sprint6.Task0.V26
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
            this.textBoxVarX_UAA = new System.Windows.Forms.TextBox();
            this.labelVarX_UAA = new System.Windows.Forms.Label();
            this.groupBoxOutput_UAA = new System.Windows.Forms.GroupBox();
            this.textBoxResult_UAA = new System.Windows.Forms.TextBox();
            this.labelResult_UAA = new System.Windows.Forms.Label();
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
            this.groupBoxCondition_UAA.Size = new System.Drawing.Size(460, 85);
            this.groupBoxCondition_UAA.TabIndex = 0;
            this.groupBoxCondition_UAA.TabStop = false;
            this.groupBoxCondition_UAA.Text = "Условие";

            // labelCondition_UAA
            this.labelCondition_UAA.AutoSize = true;
            this.labelCondition_UAA.Location = new System.Drawing.Point(10, 25);
            this.labelCondition_UAA.Name = "labelCondition_UAA";
            this.labelCondition_UAA.Size = new System.Drawing.Size(430, 30);
            this.labelCondition_UAA.TabIndex = 0;
            this.labelCondition_UAA.Text = "Дано выражение y(x) = (x^2 + 1) / (3x + 4), вычислить его значение при x = 3.\r\nРезультат вывести в TextBox. Округлить до трёх знаков после запятой.";

            // groupBoxInput_UAA
            this.groupBoxInput_UAA.Controls.Add(this.textBoxVarX_UAA);
            this.groupBoxInput_UAA.Controls.Add(this.labelVarX_UAA);
            this.groupBoxInput_UAA.Location = new System.Drawing.Point(12, 105);
            this.groupBoxInput_UAA.Name = "groupBoxInput_UAA";
            this.groupBoxInput_UAA.Size = new System.Drawing.Size(220, 80);
            this.groupBoxInput_UAA.TabIndex = 1;
            this.groupBoxInput_UAA.TabStop = false;
            this.groupBoxInput_UAA.Text = "Ввод данных";

            // labelVarX_UAA
            this.labelVarX_UAA.AutoSize = true;
            this.labelVarX_UAA.Location = new System.Drawing.Point(10, 35);
            this.labelVarX_UAA.Name = "labelVarX_UAA";
            this.labelVarX_UAA.Size = new System.Drawing.Size(85, 15);
            this.labelVarX_UAA.TabIndex = 0;
            this.labelVarX_UAA.Text = "Переменная X:";

            // textBoxVarX_UAA
            this.textBoxVarX_UAA.Location = new System.Drawing.Point(105, 32);
            this.textBoxVarX_UAA.Name = "textBoxVarX_UAA";
            this.textBoxVarX_UAA.Size = new System.Drawing.Size(100, 23);
            this.textBoxVarX_UAA.TabIndex = 1;
            this.textBoxVarX_UAA.Text = "3";
            this.textBoxVarX_UAA.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxVarX_UAA_KeyPress);

            // groupBoxOutput_UAA
            this.groupBoxOutput_UAA.Controls.Add(this.textBoxResult_UAA);
            this.groupBoxOutput_UAA.Controls.Add(this.labelResult_UAA);
            this.groupBoxOutput_UAA.Location = new System.Drawing.Point(252, 105);
            this.groupBoxOutput_UAA.Name = "groupBoxOutput_UAA";
            this.groupBoxOutput_UAA.Size = new System.Drawing.Size(220, 80);
            this.groupBoxOutput_UAA.TabIndex = 2;
            this.groupBoxOutput_UAA.TabStop = false;
            this.groupBoxOutput_UAA.Text = "Вывод данных";

            // labelResult_UAA
            this.labelResult_UAA.AutoSize = true;
            this.labelResult_UAA.Location = new System.Drawing.Point(10, 35);
            this.labelResult_UAA.Name = "labelResult_UAA";
            this.labelResult_UAA.Size = new System.Drawing.Size(62, 15);
            this.labelResult_UAA.TabIndex = 0;
            this.labelResult_UAA.Text = "Результат:";

            // textBoxResult_UAA
            this.textBoxResult_UAA.Location = new System.Drawing.Point(85, 32);
            this.textBoxResult_UAA.Name = "textBoxResult_UAA";
            this.textBoxResult_UAA.ReadOnly = true;
            this.textBoxResult_UAA.Size = new System.Drawing.Size(120, 23);
            this.textBoxResult_UAA.TabIndex = 1;

            // buttonDone_UAA
            this.buttonDone_UAA.Location = new System.Drawing.Point(12, 195);
            this.buttonDone_UAA.Name = "buttonDone_UAA";
            this.buttonDone_UAA.Size = new System.Drawing.Size(340, 35);
            this.buttonDone_UAA.TabIndex = 3;
            this.buttonDone_UAA.Text = "Выполнить";
            this.buttonDone_UAA.UseVisualStyleBackColor = true;
            this.buttonDone_UAA.Click += new System.EventHandler(this.buttonDone_UAA_Click);

            // buttonHelp_UAA
            this.buttonHelp_UAA.Location = new System.Drawing.Point(362, 195);
            this.buttonHelp_UAA.Name = "buttonHelp_UAA";
            this.buttonHelp_UAA.Size = new System.Drawing.Size(110, 35);
            this.buttonHelp_UAA.TabIndex = 4;
            this.buttonHelp_UAA.Text = "Справка";
            this.buttonHelp_UAA.UseVisualStyleBackColor = true;
            this.buttonHelp_UAA.Click += new System.EventHandler(this.buttonHelp_UAA_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 245);
            this.Controls.Add(this.buttonHelp_UAA);
            this.Controls.Add(this.buttonDone_UAA);
            this.Controls.Add(this.groupBoxOutput_UAA);
            this.Controls.Add(this.groupBoxInput_UAA);
            this.Controls.Add(this.groupBoxCondition_UAA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт #6 | Таск #0 | Вариант 26 | Устюжанин А. А.";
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
        private System.Windows.Forms.TextBox textBoxVarX_UAA;
        private System.Windows.Forms.Label labelVarX_UAA;
        private System.Windows.Forms.GroupBox groupBoxOutput_UAA;
        private System.Windows.Forms.TextBox textBoxResult_UAA;
        private System.Windows.Forms.Label labelResult_UAA;
        private System.Windows.Forms.Button buttonDone_UAA;
        private System.Windows.Forms.Button buttonHelp_UAA;
    }
}
