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
    public partial class Fm_Person_Query : Form
    {
        internal Borrower SelectedBorrower { get; set; } = null;
        public bool ReturnPerson { get; set; } = false;


        public Fm_Person_Query()
        {
            InitializeComponent();
        }

        private void Fm_Person_Query_Load(object sender, EventArgs e)
        {
            this.TSMI_Selected.Visible = this.ReturnPerson;
            this.TSMI_ReturnBook.Visible = !this.ReturnPerson;
        }


        private void Fm_Person_Query_Shown(object sender, EventArgs e)
        {
            cB_Role.SelectedIndex = 0;
            tB_Name.Focus();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (cB_Role.SelectedIndex < 0 && string.IsNullOrEmpty(tB_Code.Text) && string.IsNullOrEmpty(tB_Name.Text))
            {
                MessageBox.Show("必须选择教工或学生等角色后，填写编号与姓名方可查询！");
                tB_Name.Focus();
                return;
            }
            this.LV_Persons.Items.Clear();
            BsonExpression query = "1=1";
            switch (cB_Role.SelectedIndex)
            {
                case 0:  //学生
                    var students = Const.LiteDB.GetCollection<Student>(Const.TableName_Student);
                    //查询条件
                    if (!string.IsNullOrEmpty(tB_Code.Text))
                        query = Query.And(query, Query.StartsWith("StuCode", tB_Code.Text.Trim()));  //开头
                    if (!string.IsNullOrEmpty(tB_Name.Text))
                        query = Query.And(query, Query.Contains("Name", tB_Name.Text.Trim()));  //包含
                    var Selected_Stu = students.Find(query).ToList();
                    if (Selected_Stu != null)
                    {
                        foreach (var Stu in Selected_Stu)
                        {
                            ListViewItem Stu_Item = new ListViewItem(Stu.ID.ToString());
                            Stu_Item.SubItems.Add(Stu.Name);
                            Stu_Item.SubItems.Add(Stu.StuCode);
                            Stu_Item.SubItems.Add((Const.Number_Student_Borrow - Stu.BookNum).ToString());  //已借阅书数量
                            Stu_Item.SubItems.Add(Stu.BookNum.ToString());  //可借阅书籍数量
                            LV_Persons.Items.Add(Stu_Item);
                        }
                    }
                    break;
                case 1:  //教工
                    var teachers = Const.LiteDB.GetCollection<Teacher>(Const.TableName_Teacher);
                    //查询条件
                    if (!string.IsNullOrEmpty(tB_Code.Text))
                        query = Query.And(query, Query.StartsWith("JobCode", tB_Code.Text.Trim()));  //开头
                    if (!string.IsNullOrEmpty(tB_Name.Text))
                        query = Query.And(query, Query.Contains("Name", tB_Name.Text.Trim()));  //包含
                    var Selected_Teach = teachers.Find(query).ToList();
                    if (Selected_Teach != null)
                    {
                        foreach (var teach in Selected_Teach)
                        {
                            ListViewItem teach_Item = new ListViewItem(teach.ID.ToString());
                            teach_Item.SubItems.Add(teach.Name);
                            teach_Item.SubItems.Add(teach.JobCode);
                            teach_Item.SubItems.Add((Const.Number_Teacher_Borrow - teach.BookNum).ToString());  //已借阅数量
                            teach_Item.SubItems.Add(teach.BookNum.ToString());  //可借阅数量
                            LV_Persons.Items.Add(teach_Item);
                        }
                    }
                    break;
                default:
                    return;
            }
        }

        private void LV_Persons_MouseDown(object sender, MouseEventArgs e)
        {
            SelectedBorrower = null;
            //检查是否是右键单击，是否有借阅人选中
            if (sender is not null && e.Button == MouseButtons.Right)
            {   //获取鼠标点击位置下的 ListView 项目
                var item = ((ListView)sender).GetItemAt(e.X, e.Y);  //强制类型转换
                //如果鼠标点击在项目上，并且项目非空，则显示快捷菜单
                if (item != null)
                {
                    string code = item.SubItems[2].Text;
                    switch (cB_Role.SelectedIndex)
                    {
                        case 0:
                            SelectedBorrower = new Student();
                            ((Student)SelectedBorrower).StuCode = code;
                            break;
                        case 1:
                            SelectedBorrower = new Teacher();
                            ((Teacher)SelectedBorrower).JobCode = code;
                            break;
                        default:
                            return;
                    }
                    SelectedBorrower.ID = Convert.ToInt32(item.SubItems[0].Text);
                    SelectedBorrower.Name = item.SubItems[1].Text;
                    SelectedBorrower.BookNum = Convert.ToInt32(item.SubItems[4].Text);
                    //还书菜单是否可用
                    TSMI_ReturnBook.Enabled = Convert.ToInt32(item.SubItems[3].Text) > 0;
                    cMS_LV.Show((ListView)sender, e.Location);
                }
            }
        }

        private void TSMI_Selected_Click(object sender, EventArgs e)
        {
            if (SelectedBorrower is not null)
                DialogResult = DialogResult.OK;
        }


        private void TSMI_QueryBook_Click(object sender, EventArgs e)
        {
            if (SelectedBorrower is null) return;
            var br = SelectedBorrower.QueryBorrowedBook();
            if (br != null)
            {
                string infor = "";
                foreach (Book record in br)
                {
                    infor = infor + $"\n书名：《{record.Title}》——借阅日期：{record.BorrowedDate}";
                }
                MessageBox.Show($"借阅人【{SelectedBorrower.Name}】共借阅了 {br.Count} 本书。" + infor);
            }
            else
                MessageBox.Show("没找到借阅记录！");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TSMI_ReturnBook_Click(object sender, EventArgs e)
        {
            if (SelectedBorrower == null) return;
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
                if (fm_Person_ReturnBook.Num_Return > 0)  //还书了，更新显示数据
                {
                    LV_Persons.SelectedItems[0].SubItems[3].Text = (returnBooks.Count - fm_Person_ReturnBook.Num_Return).ToString();
                    LV_Persons.SelectedItems[0].SubItems[4].Text = (Convert.ToInt16(LV_Persons.SelectedItems[0].SubItems[4].Text) + fm_Person_ReturnBook.Num_Return).ToString();
                }
            }
        }

    }
}
