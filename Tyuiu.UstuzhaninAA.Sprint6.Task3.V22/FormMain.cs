using System;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task3.V22.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task3.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            { 17,   0, 19,  -8,  -1 },
            {  9,   4, -5,   7,  15 },
            { 11,  13,  4,  -4, -14 },
            { 11,  14,  5, -15,  16 },
            {  2, -14, -2,  11,  11 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewInMatrix_UAA.ColumnCount = columns;
            dataGridViewInMatrix_UAA.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewInMatrix_UAA.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewInMatrix_UAA.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_UAA_Click(object sender, EventArgs e)
        {
            int[,] resMtrx = ds.Calculate(mtrx);
            int rows = resMtrx.GetUpperBound(0) + 1;
            int columns = resMtrx.Length / rows;

            dataGridViewOutMatrix_UAA.ColumnCount = columns;
            dataGridViewOutMatrix_UAA.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewOutMatrix_UAA.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewOutMatrix_UAA.Rows[i].Cells[j].Value = Convert.ToString(resMtrx[i, j]);
                }
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
