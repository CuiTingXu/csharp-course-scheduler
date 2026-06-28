using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace sample1
{
    public partial class txl : Form
    {
        List<Student> Students = new List<Student>();// 学生列表
        // 等价于  Student[] Students = new Student[100];  // 定义学生数组
        string filename = Application.StartupPath + "\\通讯录.txt";
         public txl()
        {
            InitializeComponent();
        }
   
        private void button1_Click(object sender, EventArgs e)
        {
            Student stu = new Student();  // 声明一个Student类型的对象
            try
            {
                stu.Name = tb_Name.Text.Trim();
                if (rb_Male.Checked) stu.Sex = rb_Male.Text; else stu.Sex = rb_Female.Text;
                stu.Age = int.Parse(tb_age.Text.Trim());
                stu.People = cmb_People.Text.Trim();
                stu.CellPhone = tb_CellPhone.Text.Trim();
                stu.Description = "";
                foreach (CheckBox cb in groupBox1.Controls)  //遍À历GroupBox控件中的所有checkbox控件
                { if (cb.Checked) stu.Description += cb.Text + ","; }
                stu.Description = stu.Description.Trim(',');// 去掉最后一个，
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); return; }
            // 根据姓名判断该名字是否已经存在
            bool isExist = Students.Exists(s => s.Name.Equals(stu.Name));
            Student stu_new;
            if (!isExist)
                stu_new = new Student();
            else
                stu_new = Students.Find(s => s.Name.Equals(stu.Name));
            stu_new.Name = stu.Name;
            stu_new.People = stu.People;
            stu_new.CellPhone = stu.CellPhone;
            stu_new.Description = stu.Description;
            stu_new.Age = stu.Age;
            stu_new.Sex = stu.Sex;
            if (!isExist)
            {
                Students.Add(stu);  // 将stu对象添加到List中，或添加到Ì数组Students[i++] = stu;
                listBox1.Items.Add(stu.Name);
                label_Count.Text = "人数：" + Students.Count.ToString();
            }
            // 存入文件
            string[] stud = new string[Students.Count]; // 定义字符串数组准备写入文件
            int i = 0;
            foreach (Student s in Students)
                stud[i++] = String.Join(" ", new string[] { s.Name, s.Sex, s.Age.ToString(), s.People, s.CellPhone, s.Description }); // 将每一项以空格为分隔符隔开成一个新的字符串
            if (!File.Exists(filename))
            {  // 判断文件是否存在
                FileStream fs = File.Create(filename);
                fs.Close();
            } // 一定要关闭，否则会与后面文件写入发生访问冲突
            File.WriteAllLines(filename, stud);

        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("是否删除" + listBox1.SelectedItem.ToString() + "？", "询问", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);  // 提示
            if (dlg == DialogResult.No) return;
            // 删除学生列表中数据
            Student s = Students.Find(stu => stu.Name.Equals(listBox1.SelectedItem.ToString()));
            Students.Remove(s);
            listBox1.Items.Remove(listBox1.SelectedItem);
            label_Count.Text = "人数：" + listBox1.Items.Count;
            // 删除文件中信息
            string[] stud = new string[Students.Count]; // 定义字符串数组，准备写入文件
            int i = 0;
            foreach (Student st in Students)
                // 将每一项以空格为分隔符隔开成一个新的字符串
                stud[i++] = String.Join(" ", new string[] { st.Name, st.Sex, st.Age.ToString(), st.People, st.CellPhone, st.Description });
            File.WriteAllLines(filename, stud);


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
            tb_age.Text = "";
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
            Students.Clear();     // 内存信息须从文件载入
            if (!File.Exists(filename))
            {
                FileStream fs = File.Create(filename);
                fs.Close();
            }
            else
            {
                string[] stud = File.ReadAllLines(filename);  // 读取文件内容
                for (int i = 0; i < stud.Length; i++) // 以字符串方式逐一处理
                {
                    string[] stu = stud[i].Split(' ');// 以空格作为分隔符，分离学生属性信息
                    Student s = new Student();
                    s.Name = stu[0];
                    s.Sex = stu[1];
                    s.Age = int.Parse(stu[2]);
                    s.People = stu[3];
                    s.CellPhone = stu[4];
                    s.Description = stu[5];
                    Students.Add(s);
                }
            }
            foreach (Student s in Students)
            {
                listBox1.Items.Add(s.Name);    //在列表框添加姓名
                if (!cmb_People.Items.Contains(s.People))
                    cmb_People.Items.Add(s.People);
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
            if (s.Sex == "男") rb_Male.Checked = true; else rb_Female.Checked = true;
            tb_age.Text = s.Age.ToString();
            tb_CellPhone.Text = s.CellPhone.ToString();
            cmb_People.Text = s.People;
            foreach (CheckBox cb in groupBox1.Controls)
                cb.Checked = (s.Description.Contains(cb.Text));
        

        }

        private void tb_age_Validating(object sender, CancelEventArgs e)
        {
            int age;
            if (tb_age.Text.Length > 0)
                try
                {
                    age = Convert.ToInt16(tb_age.Text);
                    if (age < 15 || age > 60)
                    {
                        MessageBox.Show("年龄超出范围！");
                        tb_age.Clear();
                        tb_age.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
   

        }

        private void tb_CellPhone_Validating(object sender, CancelEventArgs e)
        {
            if (tb_CellPhone.Text.Length != 11)  // 可以通过控件的maxlength属性设置
            {
                MessageBox.Show("请输入11位手机号！");
                tb_CellPhone.Focus();
            }

        }

        private void tb_age_TextChanged(object sender, EventArgs e)
        {
            string age = tb_age.Text.Trim();
            char[] Age = new char[age.Length];
            int i = 0;
            foreach (char ch in age)
            {
                if (ch >= '0' && ch <= '9')
                    Age[i++] = ch;
            }
            tb_age.Text = new string(Age);

        }

        private void tb_CellPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != 8)// 8是BackSpace键值
            {
                e.Handled = true;  // 取消在控件中显示该字符
            }

        }
   
    }
}
