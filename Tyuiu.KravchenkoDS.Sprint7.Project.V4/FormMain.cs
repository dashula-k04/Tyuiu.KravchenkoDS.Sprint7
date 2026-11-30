using System.Drawing.Text;
using Tyuiu.KravchenkoDS.Sprint7.Project.V4.Lib;


namespace Tyuiu.KravchenkoDS.Sprint7.Project.V4
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        List<Book> allBooks_KDS = new List<Book>();
        List<Book> currentBooks_KDS = new List<Book>();
        string openedPath_KDS = "";






        public FormMain()
        {
            InitializeComponent();
        }
        private void ShowBooks_KDS(List<Book> books)
        {
            dataGridViewBooks_KDS.Rows.Clear();
            foreach (Book b in books)
            {
                dataGridViewBooks_KDS.Rows.Add(b.Author, b.Title, b.Year, b.Price,
                b.IsNew, b.Copies);

            }
            UpdateStat_KDS(books);
        }



        private void openFile_KDS()
        {
            if (openFileDialogOpen_KDS.ShowDialog() != DialogResult.OK) return;
            try
            {
                openedPath_KDS = openFileDialogOpen_KDS.FileName;
                allBooks_KDS = ds.LoadFromFile(openedPath_KDS);
                currentBooks_KDS = allBooks_KDS;
                ShowBooks_KDS(currentBooks_KDS);
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось открыть файл.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void buttonOpen_KDS_Click(object sender, EventArgs e) { openFile_KDS(); }



        private void saveFile_KDS()
        {
            if (allBooks_KDS.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Сохранение",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (saveFileDialog_KDS.ShowDialog() != DialogResult.OK) return;

            try
            {
                ds.SaveToFile(saveFileDialog_KDS.FileName, allBooks_KDS);
                MessageBox.Show("Файл сохранён.", "Сохранение",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось сохранить файл.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }








        private void buttonSave_KDS_Click(object sender, EventArgs e)
        {
            saveFile_KDS();
        }

        private void UpdateStat_KDS(List<Book> books)
        {
            labelCount_KDS.Text = "Количество книг: " + ds.GetCount(books);
            labelSum_KDS.Text = "Сумма цен: " + ds.GetSumPrice(books);
            labelAvg_KDS.Text = "Средняя цена: " + ds.GetAveragePrice(books).ToString("F2");
            labelMin_KDS.Text = "Минимальная цена: " + ds.GetMinPrice(books);
            labelMax_KDS.Text = "Максимальная цена: " + ds.GetMaxPrice(books);



        }
    }

}
