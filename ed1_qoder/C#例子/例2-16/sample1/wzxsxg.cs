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
    public partial class wzxsxg : Form
    {
        public wzxsxg()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float fontsize = label1.Font.Size;  //字号
            FontStyle style = FontStyle.Regular;  // 字形
            FontFamily fontFamily = label1.Font.FontFamily; //字体
            // 字体设置
            foreach (RadioButton rb in groupBox1.Controls)
                if (rb.Checked) fontFamily = new FontFamily(rb.Text);
            // 颜色设置
            if (rb_Blue.Checked) label1.ForeColor = Color.Blue;
            else if (rb_Green.Checked) label1.ForeColor = Color.Green;
            else if (rb_Red.Checked) label1.ForeColor = Color.Red;
            // 字形设置，此处使用位运算“|”，即每一种字形样式对应二进制中的某一位
            if (cb_Bold.CheckState == CheckState.Checked) style |= FontStyle.Bold;
            if (cb_Italic.Checked) style |= FontStyle.Italic;
            if (cb_UnderLine.Checked) style |= FontStyle.Underline;
            // 应用字体设置
            label1.Font = new Font(fontFamily, fontsize, style);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
