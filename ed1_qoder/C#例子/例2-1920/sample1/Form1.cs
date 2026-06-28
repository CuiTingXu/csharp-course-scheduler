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

        private void 打字游戏ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 dzyx = new Form3();
            dzyx.Show();

        }

        private void 简易计算器1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jsq1 fmjsq1 = new jsq1();
            fmjsq1.Show();
        }

        private void 通信录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txl fmtxl= new txl();
            fmtxl.Show();
        }

        private void 图片框ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tpk fmtpk = new tpk();
            fmtpk.Show();
        }

        private void 其他控件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           qtkj fmqt = new qtkj();
            fmqt.Show();
        }

        private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
