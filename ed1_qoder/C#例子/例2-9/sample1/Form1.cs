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
    }
}
