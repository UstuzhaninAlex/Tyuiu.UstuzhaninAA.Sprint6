using System;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task2.V2.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task2.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_UAA_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_UAA.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_UAA.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                this.dataGridViewFunction_UAA.Rows.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_UAA.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
