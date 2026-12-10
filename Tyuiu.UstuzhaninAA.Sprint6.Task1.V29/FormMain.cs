using System;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task1.V29.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task1.V29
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

                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_UAA.Text = "";
                textBoxResult_UAA.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_UAA.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_UAA.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", startStep, valueArray[i]);
                    textBoxResult_UAA.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_UAA.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
