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
    public partial class Fm_Book_Cancel : Form
    {
        public Fm_Book_Cancel()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tB_Code.Text.Trim()))
            {
                MessageBox.Show("编号不能为空！");
                tB_Code.Focus();
                return;
            }
            Book book = new Book();
            book.BookCode = tB_Code.Text.Trim();
            book.getTitle();
            tB_Title.Text = book.Title;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tB_Code.Text.Trim()))
            {
                MessageBox.Show("编号不能为空！");
                tB_Code.Focus();
                return;
            }
            if (tB_Title.Text.Trim().Length == 0)
            {
                button3_Click(sender, e);
            }
            if (MessageBox.Show($"是否要“作废”编号为【{tB_Code.Text.Trim()}】的书《{tB_Title.Text.Trim()}》？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
                var book = books.Find(u => u.BookCode == tB_Code.Text.Trim() && string.IsNullOrEmpty(u.CancelDate)).ToList();
                if (book != null && book.Count > 0)
                {
                    if (book[0].Retire())
                        MessageBox.Show("作废成功！");
                }
                else
                    MessageBox.Show("图书不存在或已经作废！");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
