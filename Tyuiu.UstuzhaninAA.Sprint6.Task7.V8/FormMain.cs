using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task7.V8.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task7.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_UAA.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_UAA.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            lines = Array.FindAll(lines, line => !string.IsNullOrWhiteSpace(line));

            rows = lines.Length;
            columns = lines[0].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c].Trim());
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_UAA_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_UAA.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_UAA.FileName;
                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_UAA.ColumnCount = columns;
                dataGridViewIn_UAA.RowCount = rows;
                dataGridViewOut_UAA.ColumnCount = columns;
                dataGridViewOut_UAA.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewIn_UAA.Columns[i].Width = 35;
                    dataGridViewOut_UAA.Columns[i].Width = 35;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewIn_UAA.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                groupBoxIn_UAA.Text = "Ввод данных: " + openFilePath;
                buttonDone_UAA.Enabled = true;
            }
        }

        private void buttonDone_UAA_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut_UAA.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_UAA.Enabled = true;
        }

        private void buttonSaveFile_UAA_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_UAA.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_UAA.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix_UAA.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix_UAA.FileName;
                FileInfo fileInfo = new FileInfo(path);
                if (fileInfo.Exists)
                {
                    File.Delete(path);
                }

                int rowCount = dataGridViewOut_UAA.RowCount;
                int colCount = dataGridViewOut_UAA.ColumnCount;
                string str = "";

                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < colCount; j++)
                    {
                        if (j != colCount - 1)
                        {
                            str = str + dataGridViewOut_UAA.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewOut_UAA.Rows[i].Cells[j].Value;
                        }
                    }

                    if (i != rowCount - 1)
                    {
                        File.AppendAllText(path, str + Environment.NewLine);
                    }
                    else
                    {
                        File.AppendAllText(path, str);
                    }
                    str = "";
                }

                MessageBox.Show("Файл успешно сохранён!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
