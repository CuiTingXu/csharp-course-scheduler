using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace sample1
{
    public partial class txl : Form
    {
        List<Student> Students = new List<Student>();// 学生列表
        // 等价于  Student[] Students = new Student[100];  // 定义学生数组


        public txl()
        {
            InitializeComponent();
        }

     
        private void textBox3_Validating(object sender, CancelEventArgs e)
        {
            int age;
            if (tb_Age.Text.Length > 0)
                try
                {
                    age = Convert.ToInt16(tb_Age.Text);
                    if (age < 15 || age > 60)
                    {
                        MessageBox.Show("年龄超出范围！");
                        tb_Age.Clear();
                        tb_Age.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
   
        }

        private void textBox5_Validating(object sender, CancelEventArgs e)
        {
            if (tb_CellPhone.Text.Length != 11)  // 可以通过控件的maxlength属性设置
            {
                MessageBox.Show("请输入11位手机号！");
                tb_CellPhone.Focus();
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string age = tb_Age.Text.Trim();
            char[] Age = new char[age.Length];
            int i = 0;
            foreach (char ch in age)
            {
                if (ch >= '0' && ch <= '9')
                    Age[i++] = ch;
            }
            tb_Age.Text = new string(Age);
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != 8)// 8是BackSpace键值
            {
                e.Handled = true;  // 取消在控件中显示该字符
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student stu = new Student();  // 声明一个Student类型的对象
            try
            {
                stu.Name = tb_Name.Text.Trim();
                if (rb_Male.Checked) stu.Sex = rb_Male.Text; else stu.Sex = rb_Female.Text;
                stu.Age = int.Parse(tb_Age.Text.Trim());
                stu.People = cmb_People.Text.Trim();
                stu.Cellphone = tb_CellPhone.Text.Trim();
                stu.Description = "";
                foreach (CheckBox cb in groupBox1.Controls)  //遍历GroupBox控件中的所有checkbox控件
                {
                    if (cb.Checked) stu.Description += cb.Text + ",";
                }
                stu.Description = stu.Description.Trim(',');// 去掉最后一个“，”
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            Students.Add(stu);  // 将stu对象添加到学生列表中，或添加到数组中Students[i++] = stu;
            listBox1.Items.Add(stu.Name);
            label_Count.Text = "人数：" + Students.Count.ToString();
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("是否删除" + listBox1.SelectedItem.ToString() + "？", "询问", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);// 提示
            if (dlg == DialogResult.No)
                return;
            // 删除学生列表中数据
            Student s = Students.Find(stu => stu.Name.Equals(listBox1.SelectedItem.ToString()));
            Students.Remove(s);
            listBox1.Items.Remove(listBox1.SelectedItem);
            label_Count.Text = "人数：" + Students.Count.ToString();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (listBox1.SelectedItem == null)  //如果未选中任意一项
                ToolStripMenuItem.Enabled = false;
            else
                ToolStripMenuItem.Enabled = true;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tb_Name.Text = "";
            tb_Age.Text = "";
            tb_CellPhone.Text = "";
            rb_Male.Checked = true;
            cmb_People.Text = "";
            cmb_People.Items.Clear();  // 清空所有选项，民族由添加数据过滤得到
            foreach (CheckBox cb in groupBox1.Controls)
                cb.Checked = false;
            listBox1.Items.Clear();
            label_Count.Text = "人数：" + listBox1.Items.Count; 

        }

        private void button3_Click(object sender, EventArgs e)
        {
            cmb_People.Items.Clear();
            listBox1.Items.Clear();
            foreach (Student s in Students)
            {
                listBox1.Items.Add(s.Name);          //在列表框添加姓名
                if (!cmb_People.Items.Contains(s.People))
                    cmb_People.Items.Add(s.People);   //在组合框添加民族
                label_Count.Text = "人数：" + listBox1.Items.Count;
            }

        }

       

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;
            // 通过姓名匹配学生对象
            Student s = Students.Find(stu => stu.Name.Equals(listBox1.SelectedItem.ToString()));
            if (s == null) return;
            tb_Name.Text = s.Name;
            if (s.Sex == "男") 
                rb_Male.Checked = true; 
            else 
                rb_Female.Checked = true;
            tb_Age.Text = s.Age.ToString();
            tb_CellPhone.Text = s.Cellphone.ToString();
            cmb_People.Text = s.People;
            foreach (CheckBox cb in groupBox1.Controls)
                cb.Checked = (s.Description.Contains(cb.Text));

        }
    }
}
