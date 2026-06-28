using LiteDB;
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
    public partial class Fm_Book_Borrow : Form
    {
        //窗体是否需要返回用户选中的图书，布尔型；
        public bool ReturnBook { get; set; } = false;
        //用户选中的图书对象，Book类。
        internal Book SelectedBook { get; set; } = null;


        public Fm_Book_Borrow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tB_Author.Text.Trim().Length == 0 && tB_Code.Text.Trim().Length == 0
                     && tB_Title.Text.Trim().Length == 0)
            {
                MessageBox.Show("请填写书名、作者、代码中至少一项内容！");
                tB_Title.Focus();
                return;
            }
            var books = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            BsonExpression query = Query.Or(Query.EQ("CancelDate", ""), Query.EQ("CancelDate", null)); //初始化一个查询类。书是有效的，尚未作废
            if (!string.IsNullOrEmpty(tB_Title.Text))
            {
                query = Query.And(query, Query.Contains("Title", tB_Title.Text.Trim()));
            }
            if (!string.IsNullOrEmpty(tB_Author.Text))
            {
                query = Query.And(query, Query.Contains("Author", tB_Author.Text.Trim()));
            }
            if (!string.IsNullOrEmpty(tB_Code.Text))
            {
                query = Query.And(query, Query.StartsWith("BookCode", tB_Code.Text.Trim()));
            }
            var results = books.Find(query);
            LV_Books.Items.Clear();
            if (results != null)
            {
                foreach (var book in results)
                {  //创建一个子项目，对应列表中一行    
                    var listViewItem = new ListViewItem(book.ID.ToString());
                    listViewItem.SubItems.Add(book.Title);
                    listViewItem.SubItems.Add(book.BookCode);
                    listViewItem.SubItems.Add(book.Author);
                    if (book.IsLocked || !string.IsNullOrEmpty(book.BorrowedDate))
                        listViewItem.SubItems.Add("否");
                    else
                        listViewItem.SubItems.Add("是");
                    listViewItem.SubItems.Add(book.BorrowedDate);
                    LV_Books.Items.Add(listViewItem);  //将创建的一行加入到列表中
                }
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LV_Books_DoubleClick(object sender, EventArgs e)
        {
            if (LV_Books.Items.Count == 0 || LV_Books.SelectedItems == null)
                return;
            SelectedBook = new Book();
            SelectedBook.ID = Convert.ToInt32(LV_Books.SelectedItems[0].SubItems[0].Text);
            SelectedBook.Title = LV_Books.SelectedItems[0].SubItems[1].Text;
            SelectedBook.BookCode = LV_Books.SelectedItems[0].SubItems[2].Text;
            SelectedBook.Author = LV_Books.SelectedItems[0].SubItems[3].Text;
            SelectedBook.IsLocked = LV_Books.SelectedItems[0].SubItems[4].Text == "否";
            SelectedBook.BorrowedDate = LV_Books.SelectedItems[0].SubItems[5].Text;
            if (ReturnBook)  //返回选中的书
                DialogResult = DialogResult.OK;
            else  //借阅书，弹出借阅人录入对话框，实现借阅功能
            {
                if (SelectedBook.IsLocked)
                {
                    MessageBox.Show("图书馆珍藏书，不可借阅！");
                    return;
                }
                else if (!string.IsNullOrEmpty(SelectedBook.BorrowedDate))
                {
                    var borrowRecords = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
                    var br = borrowRecords.Find(u => u.BookCode == SelectedBook.BookCode && string.IsNullOrEmpty(u.ReturnDate)).ToList();
                    if (br == null || br.Count == 0)
                    {
                        MessageBox.Show("没有找到借阅记录！");
                        return;
                    }
                    string personCode = br[0].PersonCode;
                    string personName = "", role = "学生";
                    switch (Const.getRole(personCode))
                    {
                        case 1: //教工
                            role = "教工";
                            personCode = Const.getRoleCode(personCode);
                            var teachers = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                            var teacher = teachers.Find(u => u.JobCode == personCode).ToList();
                            if (teacher != null && teacher.Count == 1)
                                personName = teacher[0].Name;
                            else
                            {
                                MessageBox.Show("未能在教工库中找到借阅人！");
                                return;
                            }
                            break;
                        case 2:  //学生
                            role = "学生";
                            personCode = Const.getRoleCode(personCode);
                            var students = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                            var stu = students.Find(u => u.StuCode == personCode).ToList();
                            if (stu != null && stu.Count == 1)
                                personName = stu[0].Name;
                            else
                            {
                                MessageBox.Show("未能在学生库中找到借阅人！");
                                return;
                            }
                            break;
                    }
                    if (MessageBox.Show($"确认归还？\n借阅人：{personName}（{role}）\n证件号：{personCode}", "确认还书", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                    {
                        SelectedBook.Return();
                        LV_Books.SelectedItems[0].SubItems[5].Text = string.Empty;
                        MessageBox.Show("还书成功！");
                    }
                    else
                        return;
                }
                else  //借书
                {   //弹出借阅人查询对话框，找借阅人
                    Fm_Person_Query fm_Person_Query = new Fm_Person_Query();
                    fm_Person_Query.ReturnPerson = true;
                    if (fm_Person_Query.ShowDialog() == DialogResult.OK)
                    {
                        if (fm_Person_Query.SelectedBorrower != null)
                        {
                            if (fm_Person_Query.SelectedBorrower.BookNum == 0)//可借量为0
                            {
                                var books = fm_Person_Query.SelectedBorrower.QueryBorrowedBook();
                                string infor = "";
                                if (books != null && books.Count > 0)
                                    foreach (Book record in books)
                                        infor = infor + $"\n书名：《{record.Title}》——借阅日期：{record.BorrowedDate}";
                                MessageBox.Show($"【{fm_Person_Query.SelectedBorrower.Name}】可借阅量为 0 ！\n借阅书目如下：" + infor);
                                return;
                            }
                            string borrowDate = SelectedBook.Lend(fm_Person_Query.SelectedBorrower);
                            LV_Books.SelectedItems[0].SubItems[5].Text = borrowDate;
                            LV_Books.SelectedItems[0].SubItems[4].Text = "否";
                            MessageBox.Show($"借阅成功！\n借阅人：{fm_Person_Query.SelectedBorrower.Name}\n书名：{SelectedBook.Title}");
                        }
                    }
                }
            }
        }

        private void LV_Books_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
