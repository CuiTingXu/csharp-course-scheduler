namespace LibraryIS
{
    partial class Fm_Main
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            系统管理ToolStripMenuItem = new ToolStripMenuItem();
            管理数据库表ToolStripMenuItem = new ToolStripMenuItem();
            退出ToolStripMenuItem = new ToolStripMenuItem();
            借阅人管理ToolStripMenuItem = new ToolStripMenuItem();
            学生注册ToolStripMenuItem = new ToolStripMenuItem();
            教工注册ToolStripMenuItem = new ToolStripMenuItem();
            查找借阅人ToolStripMenuItem = new ToolStripMenuItem();
            借阅人注销ToolStripMenuItem = new ToolStripMenuItem();
            图书管理ToolStripMenuItem = new ToolStripMenuItem();
            新书上架ToolStripMenuItem = new ToolStripMenuItem();
            旧书作废ToolStripMenuItem = new ToolStripMenuItem();
            借阅与归还ToolStripMenuItem = new ToolStripMenuItem();
            借书ToolStripMenuItem = new ToolStripMenuItem();
            还书ToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            tSSL_Time = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 系统管理ToolStripMenuItem, 借阅人管理ToolStripMenuItem, 图书管理ToolStripMenuItem, 借阅与归还ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 系统管理ToolStripMenuItem
            // 
            系统管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 管理数据库表ToolStripMenuItem, 退出ToolStripMenuItem });
            系统管理ToolStripMenuItem.Name = "系统管理ToolStripMenuItem";
            系统管理ToolStripMenuItem.Size = new Size(83, 24);
            系统管理ToolStripMenuItem.Text = "系统管理";
            // 
            // 管理数据库表ToolStripMenuItem
            // 
            管理数据库表ToolStripMenuItem.Name = "管理数据库表ToolStripMenuItem";
            管理数据库表ToolStripMenuItem.Size = new Size(182, 26);
            管理数据库表ToolStripMenuItem.Text = "管理数据库表";
            管理数据库表ToolStripMenuItem.Click += 管理数据库表ToolStripMenuItem_Click;
            // 
            // 退出ToolStripMenuItem
            // 
            退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
            退出ToolStripMenuItem.Size = new Size(182, 26);
            退出ToolStripMenuItem.Text = "退出";
            退出ToolStripMenuItem.Click += 退出ToolStripMenuItem_Click;
            // 
            // 借阅人管理ToolStripMenuItem
            // 
            借阅人管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 学生注册ToolStripMenuItem, 教工注册ToolStripMenuItem, 查找借阅人ToolStripMenuItem, 借阅人注销ToolStripMenuItem });
            借阅人管理ToolStripMenuItem.Name = "借阅人管理ToolStripMenuItem";
            借阅人管理ToolStripMenuItem.Size = new Size(98, 24);
            借阅人管理ToolStripMenuItem.Text = "借阅人管理";
            // 
            // 学生注册ToolStripMenuItem
            // 
            学生注册ToolStripMenuItem.Name = "学生注册ToolStripMenuItem";
            学生注册ToolStripMenuItem.Size = new Size(167, 26);
            学生注册ToolStripMenuItem.Text = "学生注册";
            学生注册ToolStripMenuItem.Click += 学生注册ToolStripMenuItem_Click;
            // 
            // 教工注册ToolStripMenuItem
            // 
            教工注册ToolStripMenuItem.Name = "教工注册ToolStripMenuItem";
            教工注册ToolStripMenuItem.Size = new Size(167, 26);
            教工注册ToolStripMenuItem.Text = "教工注册";
            教工注册ToolStripMenuItem.Click += 教工注册ToolStripMenuItem_Click;
            // 
            // 查找借阅人ToolStripMenuItem
            // 
            查找借阅人ToolStripMenuItem.Name = "查找借阅人ToolStripMenuItem";
            查找借阅人ToolStripMenuItem.Size = new Size(167, 26);
            查找借阅人ToolStripMenuItem.Text = "查找借阅人";
            查找借阅人ToolStripMenuItem.Click += 查找借阅人ToolStripMenuItem_Click;
            // 
            // 借阅人注销ToolStripMenuItem
            // 
            借阅人注销ToolStripMenuItem.Name = "借阅人注销ToolStripMenuItem";
            借阅人注销ToolStripMenuItem.Size = new Size(167, 26);
            借阅人注销ToolStripMenuItem.Text = "借阅人注销";
            借阅人注销ToolStripMenuItem.Click += 借阅人注销ToolStripMenuItem_Click;
            // 
            // 图书管理ToolStripMenuItem
            // 
            图书管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 新书上架ToolStripMenuItem, 旧书作废ToolStripMenuItem });
            图书管理ToolStripMenuItem.Name = "图书管理ToolStripMenuItem";
            图书管理ToolStripMenuItem.Size = new Size(83, 24);
            图书管理ToolStripMenuItem.Text = "图书管理";
            // 
            // 新书上架ToolStripMenuItem
            // 
            新书上架ToolStripMenuItem.Name = "新书上架ToolStripMenuItem";
            新书上架ToolStripMenuItem.Size = new Size(152, 26);
            新书上架ToolStripMenuItem.Text = "新书上架";
            新书上架ToolStripMenuItem.Click += 新书上架ToolStripMenuItem_Click;
            // 
            // 旧书作废ToolStripMenuItem
            // 
            旧书作废ToolStripMenuItem.Name = "旧书作废ToolStripMenuItem";
            旧书作废ToolStripMenuItem.Size = new Size(152, 26);
            旧书作废ToolStripMenuItem.Text = "旧书作废";
            旧书作废ToolStripMenuItem.Click += 旧书作废ToolStripMenuItem_Click;
            // 
            // 借阅与归还ToolStripMenuItem
            // 
            借阅与归还ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 借书ToolStripMenuItem, 还书ToolStripMenuItem });
            借阅与归还ToolStripMenuItem.Name = "借阅与归还ToolStripMenuItem";
            借阅与归还ToolStripMenuItem.Size = new Size(98, 24);
            借阅与归还ToolStripMenuItem.Text = "借阅与归还";
            // 
            // 借书ToolStripMenuItem
            // 
            借书ToolStripMenuItem.Name = "借书ToolStripMenuItem";
            借书ToolStripMenuItem.Size = new Size(224, 26);
            借书ToolStripMenuItem.Text = "借书";
            借书ToolStripMenuItem.Click += 借书ToolStripMenuItem_Click;
            // 
            // 还书ToolStripMenuItem
            // 
            还书ToolStripMenuItem.Name = "还书ToolStripMenuItem";
            还书ToolStripMenuItem.Size = new Size(224, 26);
            还书ToolStripMenuItem.Text = "还书";
            还书ToolStripMenuItem.Click += 还书ToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { tSSL_Time });
            statusStrip1.Location = new Point(0, 424);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // tSSL_Time
            // 
            tSSL_Time.Name = "tSSL_Time";
            tSSL_Time.Size = new Size(167, 20);
            tSSL_Time.Text = "toolStripStatusLabel1";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Fm_Main
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Fm_Main";
            Text = "图书借阅系统";
            Load += Fm_Main_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem 系统管理ToolStripMenuItem;
        private ToolStripMenuItem 管理数据库表ToolStripMenuItem;
        private ToolStripMenuItem 退出ToolStripMenuItem;
        private ToolStripMenuItem 借阅人管理ToolStripMenuItem;
        private ToolStripMenuItem 学生注册ToolStripMenuItem;
        private ToolStripMenuItem 教工注册ToolStripMenuItem;
        private ToolStripMenuItem 查找借阅人ToolStripMenuItem;
        private ToolStripMenuItem 借阅人注销ToolStripMenuItem;
        private ToolStripMenuItem 图书管理ToolStripMenuItem;
        private ToolStripMenuItem 新书上架ToolStripMenuItem;
        private ToolStripMenuItem 旧书作废ToolStripMenuItem;
        private ToolStripMenuItem 借阅与归还ToolStripMenuItem;
        private ToolStripMenuItem 借书ToolStripMenuItem;
        private ToolStripMenuItem 还书ToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tSSL_Time;
        private System.Windows.Forms.Timer timer1;
    }
}