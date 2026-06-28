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
    public partial class Fm_NewBook : Form
    {
        public Fm_NewBook()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book book = new Book();
            book.Title = tB_Title.Text.Trim();
            book.Author = tB_Author.Text.Trim();
            if (!string.IsNullOrEmpty(tB_Price.Text))
                book.Price = Convert.ToSingle(tB_Price.Text.Trim());
            else
                book.Price = 0;
            book.Description = tB_Description.Text.Trim();
            book.BookCode = tB_Code.Text.Trim();
            book.IsLocked = !cB_Locked.Checked;
            book.NewBookRegister();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
