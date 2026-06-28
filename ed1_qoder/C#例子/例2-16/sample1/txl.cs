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
            if (textBox3.Text.Length > 0)
                try
                {
                    age = Convert.ToInt16(textBox3.Text);
                    if (age < 15 || age > 60)
                    {
                        MessageBox.Show("年龄超出范围！");
                        textBox3.Clear();
                        textBox3.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
   
        }

        private void textBox5_Validating(object sender, CancelEventArgs e)
        {
            if (textBox5.Text.Length != 11)  // 可以通过控件的maxlength属性设置
            {
                MessageBox.Show("请输入11位手机号！");
                textBox5.Focus();
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string age = textBox3.Text.Trim();
            char[] Age = new char[age.Length];
            int i = 0;
            foreach (char ch in age)
            {
                if (ch >= '0' && ch <= '9')
                    Age[i++] = ch;
            }
            textBox3.Text = new string(Age);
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
                stu.Name = textBox1.Text.Trim();
                if (radioButton1.Checked)
                    stu.Sex = radioButton1.Text;
                else
                    stu.Sex = radioButton2.Text;
                stu.Age = int.Parse(textBox3.Text.Trim());
                stu.People = textBox4.Text.Trim();
                stu.Cellphone = textBox5.Text.Trim();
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
            Students.Add(stu);  // 将stu对象添加到List中，或添加到数组中Students[i++] = stu;

        }
    }
}
