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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("是否退出程序？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr == DialogResult.Yes)
                Application.Exit();

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.ForeColor = Color.Red;
        }

        private void Form2_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
        }

        private void Form2_DoubleClick(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("用户名或密码不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (textBox1.Text.Trim().ToLower() != "admin" || textBox2.Text.Trim() != "admin")
            {
                MessageBox.Show("用户名或密码错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                textBox1.SelectAll();
                textBox2.Clear();
                return;
            }

            MessageBox.Show("欢迎" + textBox1.Text + "，登录成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form1 fm1 = new Form1();  // Form1 实例化
            fm1.Show(); 
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) // 如果勾选则按钮可用，否则不可用
                button2.Enabled = true;
            else
                button2.Enabled = false;

        }
    }
}
