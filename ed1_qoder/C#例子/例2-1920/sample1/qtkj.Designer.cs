namespace sample1
{
    partial class qtkj
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("东城区");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("西城区");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("海淀区");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("朝阳区");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("昌平");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("回龙观");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("昌平区", new System.Windows.Forms.TreeNode[] {
            treeNode5,
            treeNode6});
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("北京市", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode7});
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("黄浦区");
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("虹桥区");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("徐汇区");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("上海市", new System.Windows.Forms.TreeNode[] {
            treeNode9,
            treeNode10,
            treeNode11});
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("石家庄");
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("唐山");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("秦皇岛");
            System.Windows.Forms.TreeNode treeNode16 = new System.Windows.Forms.TreeNode("河北省", new System.Windows.Forms.TreeNode[] {
            treeNode13,
            treeNode14,
            treeNode15});
            System.Windows.Forms.TreeNode treeNode17 = new System.Windows.Forms.TreeNode("和平区");
            System.Windows.Forms.TreeNode treeNode18 = new System.Windows.Forms.TreeNode("天津市", new System.Windows.Forms.TreeNode[] {
            treeNode17});
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.days = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label_Path = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(51, 29);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(552, 331);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.days);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dateTimePicker1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Size = new System.Drawing.Size(544, 302);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "DateTimePicker";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(343, 138);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 27);
            this.label4.TabIndex = 4;
            this.label4.Text = "天";
            // 
            // days
            // 
            this.days.AutoSize = true;
            this.days.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.days.ForeColor = System.Drawing.Color.Red;
            this.days.Location = new System.Drawing.Point(189, 129);
            this.days.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.days.Name = "days";
            this.days.Size = new System.Drawing.Size(137, 37);
            this.days.TabIndex = 3;
            this.days.Text = "label3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(72, 76);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 27);
            this.label2.TabIndex = 2;
            this.label2.Text = "距离今天还有";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "请选择考试时间";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(181, 20);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(317, 25);
            this.dateTimePicker1.TabIndex = 0;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label_Path);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.treeView1);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Size = new System.Drawing.Size(544, 302);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "TreeView";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label_Path
            // 
            this.label_Path.AutoSize = true;
            this.label_Path.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_Path.Location = new System.Drawing.Point(283, 66);
            this.label_Path.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Path.Name = "label_Path";
            this.label_Path.Size = new System.Drawing.Size(102, 27);
            this.label_Path.TabIndex = 2;
            this.label_Path.Text = "label6";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(269, 21);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 15);
            this.label5.TabIndex = 1;
            this.label5.Text = "你选择的是：";
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(20, 21);
            this.treeView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.treeView1.Name = "treeView1";
            treeNode1.Name = "节点1";
            treeNode1.Text = "东城区";
            treeNode2.Name = "节点2";
            treeNode2.Text = "西城区";
            treeNode3.Name = "节点3";
            treeNode3.Text = "海淀区";
            treeNode4.Name = "节点4";
            treeNode4.Text = "朝阳区";
            treeNode5.Name = "节点6";
            treeNode5.Text = "昌平";
            treeNode6.Name = "节点7";
            treeNode6.Text = "回龙观";
            treeNode7.Name = "节点5";
            treeNode7.Text = "昌平区";
            treeNode8.Name = "节点0";
            treeNode8.Text = "北京市";
            treeNode9.Name = "节点9";
            treeNode9.Text = "黄浦区";
            treeNode10.Name = "节点10";
            treeNode10.Text = "虹桥区";
            treeNode11.Name = "节点11";
            treeNode11.Text = "徐汇区";
            treeNode12.Name = "节点8";
            treeNode12.Text = "上海市";
            treeNode13.Name = "节点13";
            treeNode13.Text = "石家庄";
            treeNode14.Name = "节点14";
            treeNode14.Text = "唐山";
            treeNode15.Name = "节点15";
            treeNode15.Text = "秦皇岛";
            treeNode16.Name = "节点12";
            treeNode16.Text = "河北省";
            treeNode17.Name = "节点17";
            treeNode17.Text = "和平区";
            treeNode18.Name = "节点16";
            treeNode18.Text = "天津市";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode8,
            treeNode12,
            treeNode16,
            treeNode18});
            this.treeView1.Size = new System.Drawing.Size(195, 269);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // qtkj
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 369);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "qtkj";
            this.Text = "其他控件演示";
            this.Load += new System.EventHandler(this.qtkj_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label days;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label_Path;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TreeView treeView1;
    }
}