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
            Form1 fm1 = new Form1();  // Form1 实例化
            fm1.Show(); 
            this.Hide();
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.ForeColor = Color.Blue;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.ForeColor = this.ForeColor;
        }
    }
}
