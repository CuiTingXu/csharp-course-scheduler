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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random random = new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "当前时间：" + DateTime.Now.ToString("yyyy年MM月dd日 HH时mm分ss秒");
            //在状态栏显示当前时间
            label1.ForeColor = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
            // 生成随机颜色
            if (label1.Right >= 0)  // 判断标签的右边界是否位于窗体内
                label1.Left = label1.Left - 10;
            else
                label1.Left = this.Width;

        }
    }
}
