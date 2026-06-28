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
    public partial class tpk : Form
    {
        public tpk()
        {
            InitializeComponent();
        }

        private void tpk_Load(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = "school.jpg";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = (PictureBoxSizeMode)listBox1.SelectedIndex;
        }

    }
}
