namespace LibraryIS
{
    partial class Fm_NewBook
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
            button2 = new Button();
            button1 = new Button();
            tB_Code = new TextBox();
            tB_Title = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            label6 = new Label();
            label5 = new Label();
            tB_Author = new TextBox();
            tB_Price = new TextBox();
            tB_Description = new TextBox();
            cB_Locked = new CheckBox();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(338, 345);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(96, 40);
            button2.TabIndex = 37;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(171, 345);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(96, 40);
            button1.TabIndex = 36;
            button1.Text = "添加";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tB_Code
            // 
            tB_Code.Location = new Point(109, 31);
            tB_Code.Margin = new Padding(4, 4, 4, 4);
            tB_Code.Name = "tB_Code";
            tB_Code.Size = new Size(157, 27);
            tB_Code.TabIndex = 35;
            // 
            // tB_Title
            // 
            tB_Title.Location = new Point(109, 74);
            tB_Title.Margin = new Padding(4, 4, 4, 4);
            tB_Title.Name = "tB_Title";
            tB_Title.Size = new Size(377, 27);
            tB_Title.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(51, 115);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 32;
            label4.Text = "*作者";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 73);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 31;
            label3.Text = "*书名";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 31);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 30;
            label1.Text = "*图书编号";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(287, 34);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(219, 20);
            label2.TabIndex = 38;
            label2.Text = "每本图书都须有唯一内部编码！";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 208);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 39;
            label6.Text = "内容描述";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(58, 165);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 40;
            label5.Text = "价格";
            // 
            // tB_Author
            // 
            tB_Author.Location = new Point(109, 118);
            tB_Author.Margin = new Padding(4, 4, 4, 4);
            tB_Author.Name = "tB_Author";
            tB_Author.Size = new Size(377, 27);
            tB_Author.TabIndex = 41;
            // 
            // tB_Price
            // 
            tB_Price.Location = new Point(109, 161);
            tB_Price.Margin = new Padding(4, 4, 4, 4);
            tB_Price.Name = "tB_Price";
            tB_Price.Size = new Size(157, 27);
            tB_Price.TabIndex = 42;
            // 
            // tB_Description
            // 
            tB_Description.Location = new Point(109, 205);
            tB_Description.Margin = new Padding(4, 4, 4, 4);
            tB_Description.Multiline = true;
            tB_Description.Name = "tB_Description";
            tB_Description.ScrollBars = ScrollBars.Vertical;
            tB_Description.Size = new Size(377, 104);
            tB_Description.TabIndex = 43;
            // 
            // cB_Locked
            // 
            cB_Locked.AutoSize = true;
            cB_Locked.Checked = true;
            cB_Locked.CheckState = CheckState.Checked;
            cB_Locked.Location = new Point(314, 165);
            cB_Locked.Margin = new Padding(4, 4, 4, 4);
            cB_Locked.Name = "cB_Locked";
            cB_Locked.Size = new Size(76, 24);
            cB_Locked.TabIndex = 44;
            cB_Locked.Text = "可借阅";
            cB_Locked.UseVisualStyleBackColor = true;
            // 
            // Fm_NewBook
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(543, 419);
            Controls.Add(cB_Locked);
            Controls.Add(tB_Description);
            Controls.Add(tB_Price);
            Controls.Add(tB_Author);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tB_Code);
            Controls.Add(tB_Title);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Fm_NewBook";
            StartPosition = FormStartPosition.CenterParent;
            Text = "新书上架";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private TextBox tB_Code;
        private TextBox tB_Title;
        private Label label4;
        private Label label3;
        private Label label1;
        private Label label2;
        private Label label6;
        private Label label5;
        private TextBox tB_Author;
        private TextBox tB_Price;
        private TextBox tB_Description;
        private CheckBox cB_Locked;
    }
}