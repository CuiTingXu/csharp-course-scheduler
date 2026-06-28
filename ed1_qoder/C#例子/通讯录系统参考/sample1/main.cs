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
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
        }

     private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
     {
         DialogResult dr = MessageBox.Show("是否退出程序？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
         if (dr == DialogResult.Yes)
             Application.Exit();
     }

     private void 通信录ToolStripMenuItem_Click_1(object sender, EventArgs e)
     {
         txl fmtxl = new txl();
         fmtxl.Show();
     }

     Random random = new Random();
     private void timer1_Tick(object sender, EventArgs e)
     {
         toolStripStatusLabel1.Text = "当前时间：" + DateTime.Now.ToString("yyyy年MM月dd日 HH时mm分ss秒");
         //在状态栏显示当前时间
         if (label1.Right >= 0)  // 判断标签的右边界是否位于窗体内
             label1.Left = label1.Left - 5;
         else
             label1.Left = this.Width;

     }
    }
}
