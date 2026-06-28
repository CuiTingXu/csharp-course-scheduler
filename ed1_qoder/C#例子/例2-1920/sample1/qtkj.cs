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
    public partial class qtkj : Form
    {
        public qtkj()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan ts = dateTimePicker1.Value - DateTime.Now;
            days.Text = ts.Days.ToString();

        }

        private void qtkj_Load(object sender, EventArgs e)
        {
            dateTimePicker1.MinDate = DateTime.Now;
            dateTimePicker1.Value = DateTime.Now;
            days.Text = "0";

        }

        List<string> NameList = new List<string>(); // 存储节点序列
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {     
            NameList.Clear();  // 清除已有的节点序列
            getParentNodeName(treeView1.SelectedNode, NameList);  // 调用函数获得节点序列
            NameList.Reverse(); //反转节点序列，目的是从根节点开始显示
            label_Path.Text = string.Join("\n", NameList.ToArray()); // 通过Join()方法连接各节点
        }

        private void getParentNodeName(TreeNode node, List<string> nl)
        {
            nl.Add(node.Text);  // 添加选中的节点名称
            if (node.Parent!=null)  // 递归遍历，直至根节点
                getParentNodeName(node.Parent, nl); 
        }

    }
}
