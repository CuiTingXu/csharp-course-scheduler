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
    public partial class Fm_Person_Cancel : Form
    {
        public Fm_Person_Cancel()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tB_Code.Text.Trim()))
            {
                MessageBox.Show("编码不能为空！");
                tB_Code.Focus();
                return;
            }
            if (tB_Name.Text.Trim().Length == 0)
            {
                MessageBox.Show("姓名不能为空！");
                tB_Name.Focus();
                return;
            }
            switch (cB_Class.SelectedIndex)
            {
                case 0: //学生
                    Student student = new Student();
                    student.StuCode = tB_Code.Text.Trim();
                    student.Name = tB_Name.Text.Trim();
                    student.Cancel();
                    break;
                case 1:  //教工
                    Teacher teacher = new Teacher();
                    teacher.JobCode = tB_Code.Text.Trim();
                    teacher.Name = tB_Name.Text.Trim();
                    teacher.Cancel();
                    break;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
