using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.KravchenkoDS.Sprint7.Project.V4.Lib;
namespace Tyuiu.KravchenkoDS.Sprint7.Project.V4
{
    public partial class FormBook_KDS : Form
    {
        public Book BookData_KDS;
        public FormBook_KDS()
        {
            InitializeComponent();
           
        }
        public void LoadBook_KDS(Book book)
        {
            Text = "Изменить книгу";
            textBoxAuthor_KDS.Text = book.Author;
            textBoxTitle_KDS.Text = book.Title;
            numericUpDownYear_KDS.Value = book.Year;
            numericUpDownPrice_KDS.Value = book.Price;
            checkBoxIsNew_KDS.Checked = book.IsNew;
            numericUpDownCopies_KDS.Value = book.Copies;
        }

        private void buttonOk_KDS_Click(object sender, EventArgs e)
        {
            if (textBoxAuthor_KDS.Text == "" || textBoxTitle_KDS.Text == "")
            {
                MessageBox.Show("Заполните автора и название.", "Ввод данных",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookData_KDS = new Book();
            BookData_KDS.Author = textBoxAuthor_KDS.Text;
            BookData_KDS.Title = textBoxTitle_KDS.Text;
            BookData_KDS.Year = Convert.ToInt32(numericUpDownYear_KDS.Value);
            BookData_KDS.Price = Convert.ToInt32(numericUpDownPrice_KDS.Value);
            BookData_KDS.IsNew = checkBoxIsNew_KDS.Checked;
            BookData_KDS.Copies = Convert.ToInt32(numericUpDownCopies_KDS.Value);

            DialogResult = DialogResult.OK;
        }
    }
}
