using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryIS
{
    public partial class Fm_Person_ReturnBook : Form
    {
        public int Num_Return { get; set; } = 0;
        public Fm_Person_ReturnBook()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int count = 0;
            foreach (ListViewItem item in LV_ReturnBooks.Items)
            {
                if (item.Checked && !string.IsNullOrEmpty(item.SubItems[3].Text))
                {
                    Book book = new Book();
                    book.ID = Convert.ToInt32(item.SubItems[1].Text);
                    book.Title = item.SubItems[2].Text;
                    book.BookCode = item.SubItems[3].Text;
                    book.BorrowedDate = item.SubItems[4].Text;
                    if (book.Return())
                    {
                        item.SubItems[4].Text = "";
                        count++;
                    }
                }
            }
            if (count > 0)
            {
                Num_Return += count;
                MessageBox.Show($"成功归还{count}本书。\n共归还 {Num_Return} 本。");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
