using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task4.V28.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task4.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        double[] currentValues;
        int currentStart;

        private void buttonDone_UAA_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_UAA.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_UAA.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                currentValues = valueArray;
                currentStart = startStep;

                textBoxResult_UAA.Text = "";
                textBoxResult_UAA.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_UAA.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_UAA.AppendText("+----------+----------+" + Environment.NewLine);

                int x = startStep;
                for (int i = 0; i <= len - 1; i++)
                {
                    string strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", x, valueArray[i]);
                    textBoxResult_UAA.AppendText(strLine + Environment.NewLine);
                    x++;
                }

                textBoxResult_UAA.AppendText("+----------+----------+" + Environment.NewLine);

                pictureBoxGraph_UAA.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxGraph_UAA_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int w = pictureBoxGraph_UAA.Width;
            int h = pictureBoxGraph_UAA.Height;

            Pen axisPen = new Pen(Color.Gray, 1);
            g.DrawLine(axisPen, 30, h / 2, w - 10, h / 2);
            g.DrawLine(axisPen, w / 2, 10, w / 2, h - 20);

            if (currentValues == null || currentValues.Length < 2)
                return;

            double minY = currentValues[0];
            double maxY = currentValues[0];
            for (int i = 1; i < currentValues.Length; i++)
            {
                if (currentValues[i] < minY) minY = currentValues[i];
                if (currentValues[i] > maxY) maxY = currentValues[i];
            }

            if (Math.Abs(maxY - minY) < 0.001)
            {
                maxY += 1;
                minY -= 1;
            }

            int plotLeft = 35;
            int plotRight = w - 15;
            int plotTop = 15;
            int plotBottom = h - 25;

            PointF[] points = new PointF[currentValues.Length];
            for (int i = 0; i < currentValues.Length; i++)
            {
                float px = plotLeft + (float)i / (currentValues.Length - 1) * (plotRight - plotLeft);
                float py = plotBottom - (float)((currentValues[i] - minY) / (maxY - minY)) * (plotBottom - plotTop);
                points[i] = new PointF(px, py);
            }

            Pen graphPen = new Pen(Color.Blue, 2);
            g.DrawLines(graphPen, points);

            for (int i = 0; i < points.Length; i++)
            {
                g.FillEllipse(Brushes.Red, points[i].X - 3, points[i].Y - 3, 6, 6);
            }
        }

        private void buttonSave_UAA_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V28.txt");
                File.WriteAllText(path, textBoxResult_UAA.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранён успешно!\nОткрыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
