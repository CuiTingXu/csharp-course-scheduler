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
    public partial class Fm_Main : Form
    {
        public Fm_Main()
        {
            InitializeComponent();
        }

        private void Fm_Main_Load(object sender, EventArgs e)
        { //以对话框形式显示管理员登录窗体，只能等该窗体操作完成后方可切换到其他窗体
            Fm_Logging fm_Logging = new Fm_Logging();
            if (fm_Logging.ShowDialog() != DialogResult.OK)
                Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tSSL_Time.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("是否确认退出系统？", "确认", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                Application.Exit();
        }

        private void 学生注册ToolStripMenuItem_Click(object sender, EventArgs e)
        {  //学生注册窗体名为 Fm_Register_Stu 
            Fm_Register_Stu fmstureg = new Fm_Register_Stu();
            fmstureg.ShowDialog();
        }

        private void 管理数据库表ToolStripMenuItem_Click(object sender, EventArgs e)
        {  //管理数据库表窗体名为 Fm_DB_ShowTables 
            Fm_DB_ShowTables fmdbshow = new Fm_DB_ShowTables();
            fmdbshow.ShowDialog();
        }

        private void 教工注册ToolStripMenuItem_Click(object sender, EventArgs e)
        {  //教工注册窗体名为 Fm_Register_Teach 
            Fm_Register_Teach fmregtea = new Fm_Register_Teach();
            fmregtea.ShowDialog();
        }

        private void 查找借阅人ToolStripMenuItem_Click(object sender, EventArgs e)
        {  // 查找借阅人窗体名为 Fm_Person_Query
            Fm_Person_Query fmpsnqry = new Fm_Person_Query();
            fmpsnqry.ShowDialog();
        }

        private void 借阅人注销ToolStripMenuItem_Click(object sender, EventArgs e)
        {  // 借阅人注销窗体名为 Fm_Person_Cancel
            Fm_Person_Cancel fmpsncancl = new Fm_Person_Cancel();
            fmpsncancl.ShowDialog();
        }

        private void 新书上架ToolStripMenuItem_Click(object sender, EventArgs e)
        {  // 新书上架窗体名为 Fm_NewBook
            Fm_NewBook fmnewbk = new Fm_NewBook();
            fmnewbk.ShowDialog();
        }

        private void 旧书作废ToolStripMenuItem_Click(object sender, EventArgs e)
        {  // 旧书作废窗体名为 Fm_Book_Cancel
            Fm_Book_Cancel fmbkcancl = new Fm_Book_Cancel();
            fmbkcancl.ShowDialog();
        }

        private void 借书ToolStripMenuItem_Click(object sender, EventArgs e)
        {  // 借书窗体名为 Fm_Book_Borrow
            Fm_Book_Borrow fmbkbrow = new Fm_Book_Borrow();
            fmbkbrow.ShowDialog();
        }

        private void 还书ToolStripMenuItem_Click(object sender, EventArgs e)
        {  // 还书窗体名为 Fm_Book_Return
            Fm_Book_Return fmbkrtn = new Fm_Book_Return();
            fmbkrtn.ShowDialog();
        }
    }
}
