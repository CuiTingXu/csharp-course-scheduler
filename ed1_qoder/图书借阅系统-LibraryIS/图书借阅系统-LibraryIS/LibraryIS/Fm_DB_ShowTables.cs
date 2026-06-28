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
    public partial class Fm_DB_ShowTables : Form
    {
        public Fm_DB_ShowTables()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Fm_DB_ShowTables_Load(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            //图书表
            var table_Book = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
            var list_Book = table_Book.FindAll().ToList();
            LV_Books.Items.Clear();
            foreach (var item in list_Book)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = item.BookCode;
                lvi.SubItems.Add(item.Title.ToString());
                lvi.SubItems.Add(item.Author.ToString());
                lvi.SubItems.Add(item.Price.ToString());
                if (item.IsLocked)
                {
                    lvi.SubItems.Add("不可借阅");
                    lvi.ForeColor = Color.Red;
                }
                else if (!string.IsNullOrEmpty(item.BorrowedDate))
                {
                    lvi.SubItems.Add("借出");
                    lvi.ForeColor = Color.Gray;
                }
                else if (!string.IsNullOrEmpty(item.CancelDate))
                {
                    lvi.SubItems.Add("作废");
                    lvi.ForeColor = Color.Purple;
                }
                else
                {
                    lvi.SubItems.Add("在馆");
                    lvi.ForeColor = Color.Green;
                }
                LV_Books.Items.Add(lvi);
            }
            //学生表
            var table_Stu = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
            var list_Stu = table_Stu.FindAll().ToList();
            LV_Students.Items.Clear();
            foreach (var item in list_Stu)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = item.StuCode;
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add(item.Major);
                lvi.SubItems.Add(item.CellPhone);
                LV_Students.Items.Add(lvi);
            }
            //教工表
            var table_Tea = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
            var list_Tea = table_Tea.FindAll().ToList();
            LV_Teachers.Items.Clear();
            foreach (var item in list_Tea)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = item.JobCode;
                lvi.SubItems.Add(item.Name);
                lvi.SubItems.Add(item.Department);
                lvi.SubItems.Add(item.CellPhone);
                LV_Teachers.Items.Add(lvi);
            }
            //借阅记录表
            var table_BR = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
            var list_BR = table_BR.FindAll().ToList();
            LV_BRs.Items.Clear();
            foreach (var item in list_BR)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = item.PersonCode;
                lvi.SubItems.Add(item.BookCode.ToString());
                lvi.SubItems.Add(item.BorrowDate);
                lvi.SubItems.Add(item.ReturnDate);
                LV_BRs.Items.Add(lvi);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("您确认要清空数据库么？", "确认", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                return;
            int num_delete = 0;
            switch (tabControl1.SelectedIndex)
            {
                case 0:  //图书表
                    var table_Book = Const.LiteDB.GetCollection<Book>(Const.TableName_Book);
                    num_delete = table_Book.DeleteAll();
                    break;
                case 1:  //学生表
                    var table_Student = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                    num_delete = table_Student.DeleteAll();
                    break;
                case 2:  //教工表
                    var table_Teacher = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                    num_delete = table_Teacher.DeleteAll();
                    break;
                case 3:  //借阅记录表
                    var table_BR = Const.LiteDB.GetCollection<BorrowRecord>(Const.TableName_BorrowRecord);
                    num_delete = table_BR.DeleteAll();
                    break;
            }
            Fm_DB_ShowTables_Load(sender, e);
            MessageBox.Show("成功删除【" + num_delete.ToString() + "】条记录！");
        }

    }
}
