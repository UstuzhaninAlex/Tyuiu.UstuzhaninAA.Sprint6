using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task5.V20.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task5.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = Path.Combine(@"C:\", "DataSprint6", "InPutFileTask5V20.txt");
        double[] numsMass;

        private void buttonDone_UAA_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(path))
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        path = openFileDialog.FileName;
                    }
                    else
                    {
                        return;
                    }
                }

                dataGridViewNums_UAA.Rows.Clear();
                numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewNums_UAA.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                }

                pictureBoxChart_UAA.Invalidate();
            }
            catch
            {
                MessageBox.Show("Ошибка при чтении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxChart_UAA_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int w = pictureBoxChart_UAA.Width;
            int h = pictureBoxChart_UAA.Height;

            if (numsMass == null || numsMass.Length == 0)
                return;

            double maxVal = 1;
            for (int i = 0; i < numsMass.Length; i++)
            {
                if (Math.Abs(numsMass[i]) > maxVal)
                    maxVal = Math.Abs(numsMass[i]);
            }

            int margin = 25;
            int baseLineY = h - margin;
            g.DrawLine(Pens.Black, margin, baseLineY, w - margin, baseLineY);
            g.DrawLine(Pens.Black, margin, margin, margin, baseLineY);

            int barAreaWidth = (w - 2 * margin) / numsMass.Length;
            int barWidth = Math.Max(10, barAreaWidth - 10);

            for (int i = 0; i < numsMass.Length; i++)
            {
                int barHeight = (int)((Math.Abs(numsMass[i]) / maxVal) * (h - 2 * margin - 15));
                int x = margin + i * barAreaWidth + (barAreaWidth - barWidth) / 2;
                int y = baseLineY - barHeight;

                g.FillRectangle(Brushes.SteelBlue, x, y, barWidth, Math.Max(2, barHeight));
                g.DrawString(numsMass[i].ToString(), this.Font, Brushes.Black, x, y - 16);
                g.DrawString(i.ToString(), this.Font, Brushes.Black, x + barWidth / 3, baseLineY + 3);
            }
        }

        private void buttonOpenFile_UAA_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(path))
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        path = openFileDialog.FileName;
                    }
                    else
                    {
                        return;
                    }
                }

                System.Diagnostics.Process txt = new System.Diagnostics.Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
            catch
            {
                MessageBox.Show("Не удалось открыть файл", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
