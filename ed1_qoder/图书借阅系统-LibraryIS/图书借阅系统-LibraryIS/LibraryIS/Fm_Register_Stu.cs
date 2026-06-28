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
    public partial class Fm_Register_Stu : Form
    {
        public Fm_Register_Stu()
        {
            InitializeComponent();
        }

        private void tB_StuCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            //只允许输入数字
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void tB_Cellphone_KeyPress(object sender, KeyPressEventArgs e)
        {
            //只允许输入数字
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student stu = new Student();
            stu.Name = tB_Name.Text;
            stu.StuCode = tB_StuCode.Text;
            stu.CellPhone = tB_Cellphone.Text;
            stu.Major = cB_Major.Text;
            stu.Register();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
