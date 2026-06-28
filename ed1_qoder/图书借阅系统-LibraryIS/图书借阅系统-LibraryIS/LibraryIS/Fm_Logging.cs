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
    public partial class Fm_Logging : Form
    {
        public Fm_Logging()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tB_Name.Text.Trim().Length == 0 || tB_PWD.Text.Trim().Length == 0)
            {
                tB_Name.Focus();     //使控件对象获得输入焦点
                MessageBox.Show("用户名或密码不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (tB_Name.Text.Trim() != "admin" && tB_PWD.Text.Trim() != "123456")
            {
                tB_Name.Focus();
                MessageBox.Show("用户名或密码不正确！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.DialogResult = DialogResult.OK;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (tB_PWD.PasswordChar == '*')
                tB_PWD.PasswordChar = '\0';
            else
                tB_PWD.PasswordChar = '*';
        }


    }
}
