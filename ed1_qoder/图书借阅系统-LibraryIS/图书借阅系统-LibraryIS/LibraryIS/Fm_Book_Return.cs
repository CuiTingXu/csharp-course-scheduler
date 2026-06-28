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
    public partial class Fm_Book_Return : Form
    {
        public Fm_Book_Return()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tB_Code.Text.Trim()))
            {
                MessageBox.Show("编号不能为空！");
                tB_Code.Focus();
                return;
            }
            Book book = new Book();
            book.BookCode = tB_Code.Text.Trim();
            string bookTitle = book.getTitle();
            if (string.IsNullOrEmpty(bookTitle)) return;
            if (MessageBox.Show($"是否要归还《{book.Title}》？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                if (book.Return())
                {
                    MessageBox.Show("归还成功！");
                    tB_Code.Text = string.Empty;
                    tB_Code.Focus();
                    return;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tB_PersonCode.Text.Trim()))
            {
                MessageBox.Show("请输入证件号！");
                tB_PersonCode.Focus();
                return;
            }
            Borrower SelectedBorrower;
            //查找借阅人
            string code = tB_PersonCode.Text.Trim();
            switch (cB_Role.SelectedIndex)
            {
                case 0: //学生，检测身份号码是否正确
                    var students = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                    var stu = students.Find(x => x.StuCode == code && x.Valid).ToList();
                    if (stu == null || stu.Count == 0)
                    {
                        MessageBox.Show($"学生库中没有该学号【{code}】对应的学生！\n请重新输入！");
                        tB_PersonCode.Focus();
                        return;
                    }
                    SelectedBorrower = new Student();
                    ((Student)SelectedBorrower).StuCode = code;
                    break;
                case 1:       //教工， 检测身份号码是否正确
                    var teachers = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                    var teacher = teachers.Find(x => x.JobCode == code && x.Valid);
                    if (teacher == null || teacher.Count() == 0)
                    {
                        MessageBox.Show($"教工库中没有该教工号【{code}】对应的教工！\n请重新输入！");
                        tB_PersonCode.Focus();
                        return;
                    }
                    SelectedBorrower = new Teacher();
                    ((Teacher)SelectedBorrower).JobCode = code;
                    break;
                default:
                    return;
            }
            //还书
            var returnBooks = SelectedBorrower.QueryBorrowedBook();
            if (returnBooks != null && returnBooks.Count > 0)
            {
                Fm_Person_ReturnBook fm_Person_ReturnBook = new Fm_Person_ReturnBook();
                foreach (Book record in returnBooks)
                {
                    ListViewItem item = new ListViewItem("");
                    item.SubItems.Add(record.ID.ToString());
                    item.SubItems.Add(record.Title);
                    item.SubItems.Add(record.BookCode);
                    item.SubItems.Add(record.BorrowedDate);

                    fm_Person_ReturnBook.LV_ReturnBooks.Items.Add(item);
                }
                fm_Person_ReturnBook.ShowDialog();
            }
            else
                MessageBox.Show("该借阅人没有借阅图书！");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tB_PersonCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r' && !string.IsNullOrEmpty(tB_PersonCode.Text.Trim()))
                button1_Click(sender, e);
        }

        private void tB_Code_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r' && !string.IsNullOrEmpty(tB_Code.Text))
                button3_Click(sender, e);
        }

    }
}
