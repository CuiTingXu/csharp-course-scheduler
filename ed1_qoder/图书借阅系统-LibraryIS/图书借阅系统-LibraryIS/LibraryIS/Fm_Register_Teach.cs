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
    public partial class Fm_Register_Teach : Form
    {
        public Fm_Register_Teach()
        {
            InitializeComponent();
        }

        private void tB_JobCode_KeyPress(object sender, KeyPressEventArgs e)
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
            Teacher teacher = new Teacher();
            teacher.Name = tB_Name.Text;
            teacher.CellPhone = tB_Cellphone.Text;
            teacher.JobCode = tB_JobCode.Text;
            teacher.Department = cB_Department.Text;
            teacher.Register();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
