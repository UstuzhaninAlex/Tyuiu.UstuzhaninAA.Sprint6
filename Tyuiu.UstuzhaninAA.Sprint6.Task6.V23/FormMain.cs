using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint6.Task6.V23.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint6.Task6.V23
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_UAA_Click(object sender, EventArgs e)
        {
            openFileDialogTask_UAA.ShowDialog();
            openFilePath = openFileDialogTask_UAA.FileName;

            if (!string.IsNullOrEmpty(openFilePath) && File.Exists(openFilePath))
            {
                textBoxIn_UAA.Text = File.ReadAllText(openFilePath);
                groupBoxIn_UAA.Text = "Ввод данных: " + openFilePath;
                buttonDone_UAA.Enabled = true;
            }
        }

        private void buttonDone_UAA_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePath) && File.Exists(openFilePath))
            {
                textBoxOut_UAA.Text = ds.CollectTextFromFile(openFilePath);
            }
            else
            {
                MessageBox.Show("Сначала выберите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_UAA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИСПб-26-1 Устюжанин Алексей Андреевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
