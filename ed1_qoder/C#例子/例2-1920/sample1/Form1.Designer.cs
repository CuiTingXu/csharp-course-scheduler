namespace sample1
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.个人资料ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.通信录ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.退出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.我的工具ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.简易计算器1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.简易计算器2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.打字游戏ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.学习资料ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.单选按钮及复选框ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.图片框ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.其他控件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("隶书", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(58, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(500, 48);
            this.label1.TabIndex = 0;
            this.label1.Text = "我的第一个窗体程序！";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.个人资料ToolStripMenuItem,
            this.我的工具ToolStripMenuItem,
            this.学习资料ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(9, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(597, 34);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 个人资料ToolStripMenuItem
            // 
            this.个人资料ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.通信录ToolStripMenuItem,
            this.退出ToolStripMenuItem});
            this.个人资料ToolStripMenuItem.Name = "个人资料ToolStripMenuItem";
            this.个人资料ToolStripMenuItem.Size = new System.Drawing.Size(94, 28);
            this.个人资料ToolStripMenuItem.Text = "个人资料";
            // 
            // 通信录ToolStripMenuItem
            // 
            this.通信录ToolStripMenuItem.Name = "通信录ToolStripMenuItem";
            this.通信录ToolStripMenuItem.Size = new System.Drawing.Size(152, 28);
            this.通信录ToolStripMenuItem.Text = "通信录";
            this.通信录ToolStripMenuItem.Click += new System.EventHandler(this.通信录ToolStripMenuItem_Click);
            // 
            // 退出ToolStripMenuItem
            // 
            this.退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
            this.退出ToolStripMenuItem.Size = new System.Drawing.Size(152, 28);
            this.退出ToolStripMenuItem.Text = "退出";
            this.退出ToolStripMenuItem.Click += new System.EventHandler(this.退出ToolStripMenuItem_Click);
            // 
            // 我的工具ToolStripMenuItem
            // 
            this.我的工具ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.简易计算器1ToolStripMenuItem,
            this.简易计算器2ToolStripMenuItem,
            this.打字游戏ToolStripMenuItem});
            this.我的工具ToolStripMenuItem.Name = "我的工具ToolStripMenuItem";
            this.我的工具ToolStripMenuItem.Size = new System.Drawing.Size(94, 28);
            this.我的工具ToolStripMenuItem.Text = "我的工具";
            // 
            // 简易计算器1ToolStripMenuItem
            // 
            this.简易计算器1ToolStripMenuItem.Name = "简易计算器1ToolStripMenuItem";
            this.简易计算器1ToolStripMenuItem.Size = new System.Drawing.Size(181, 28);
            this.简易计算器1ToolStripMenuItem.Text = "简易计算器1";
            this.简易计算器1ToolStripMenuItem.Click += new System.EventHandler(this.简易计算器1ToolStripMenuItem_Click);
            // 
            // 简易计算器2ToolStripMenuItem
            // 
            this.简易计算器2ToolStripMenuItem.Name = "简易计算器2ToolStripMenuItem";
            this.简易计算器2ToolStripMenuItem.Size = new System.Drawing.Size(181, 28);
            this.简易计算器2ToolStripMenuItem.Text = "简易计算器2";
            // 
            // 打字游戏ToolStripMenuItem
            // 
            this.打字游戏ToolStripMenuItem.Name = "打字游戏ToolStripMenuItem";
            this.打字游戏ToolStripMenuItem.Size = new System.Drawing.Size(181, 28);
            this.打字游戏ToolStripMenuItem.Text = "打字游戏";
            this.打字游戏ToolStripMenuItem.Click += new System.EventHandler(this.打字游戏ToolStripMenuItem_Click);
            // 
            // 学习资料ToolStripMenuItem
            // 
            this.学习资料ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.单选按钮及复选框ToolStripMenuItem,
            this.图片框ToolStripMenuItem,
            this.其他控件ToolStripMenuItem});
            this.学习资料ToolStripMenuItem.Name = "学习资料ToolStripMenuItem";
            this.学习资料ToolStripMenuItem.Size = new System.Drawing.Size(94, 28);
            this.学习资料ToolStripMenuItem.Text = "学习资料";
            // 
            // 单选按钮及复选框ToolStripMenuItem
            // 
            this.单选按钮及复选框ToolStripMenuItem.Name = "单选按钮及复选框ToolStripMenuItem";
            this.单选按钮及复选框ToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.单选按钮及复选框ToolStripMenuItem.Text = "单选按钮及复选框";
            // 
            // 图片框ToolStripMenuItem
            // 
            this.图片框ToolStripMenuItem.Name = "图片框ToolStripMenuItem";
            this.图片框ToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.图片框ToolStripMenuItem.Text = "图片框";
            this.图片框ToolStripMenuItem.Click += new System.EventHandler(this.图片框ToolStripMenuItem_Click);
            // 
            // 其他控件ToolStripMenuItem
            // 
            this.其他控件ToolStripMenuItem.Name = "其他控件ToolStripMenuItem";
            this.其他控件ToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
            this.其他控件ToolStripMenuItem.Text = "其他控件";
            this.其他控件ToolStripMenuItem.Click += new System.EventHandler(this.其他控件ToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 382);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 个人资料ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 通信录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 退出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 我的工具ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 简易计算器1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 简易计算器2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 打字游戏ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 学习资料ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 单选按钮及复选框ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 图片框ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 其他控件ToolStripMenuItem;
    }
}

