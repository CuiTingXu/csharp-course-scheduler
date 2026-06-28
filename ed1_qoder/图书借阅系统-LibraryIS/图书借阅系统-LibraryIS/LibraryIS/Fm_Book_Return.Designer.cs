namespace LibraryIS
{
    partial class Fm_Book_Return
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
            groupBox1 = new GroupBox();
            button1 = new Button();
            tB_Code = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            panel1 = new Panel();
            button3 = new Button();
            button2 = new Button();
            tB_PersonCode = new TextBox();
            cB_Role = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(tB_Code);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 4, 4, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 4, 4, 4);
            groupBox1.Size = new Size(568, 88);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "按图书编号归还";
            // 
            // button1
            // 
            button1.Location = new Point(415, 31);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(120, 39);
            button1.TabIndex = 5;
            button1.Text = "归还图书";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tB_Code
            // 
            tB_Code.Location = new Point(167, 36);
            tB_Code.Margin = new Padding(4, 4, 4, 4);
            tB_Code.Name = "tB_Code";
            tB_Code.Size = new Size(211, 27);
            tB_Code.TabIndex = 1;
            tB_Code.KeyPress += tB_Code_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 40);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 0;
            label1.Text = "*图书编号";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(panel1);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(tB_PersonCode);
            groupBox2.Controls.Add(cB_Role);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 88);
            groupBox2.Margin = new Padding(4, 4, 4, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 4, 4, 4);
            groupBox2.Size = new Size(568, 197);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "按借阅人归还";
            // 
            // panel1
            // 
            panel1.Controls.Add(button3);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(4, 138);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(560, 55);
            panel1.TabIndex = 5;
            // 
            // button3
            // 
            button3.Location = new Point(411, 8);
            button3.Margin = new Padding(4, 4, 4, 4);
            button3.Name = "button3";
            button3.Size = new Size(120, 39);
            button3.TabIndex = 5;
            button3.Text = "关闭";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(415, 65);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(120, 39);
            button2.TabIndex = 4;
            button2.Text = "借阅人还书";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // tB_PersonCode
            // 
            tB_PersonCode.Location = new Point(167, 80);
            tB_PersonCode.Margin = new Padding(4, 4, 4, 4);
            tB_PersonCode.Name = "tB_PersonCode";
            tB_PersonCode.Size = new Size(211, 27);
            tB_PersonCode.TabIndex = 3;
            tB_PersonCode.KeyPress += tB_PersonCode_KeyPress;
            // 
            // cB_Role
            // 
            cB_Role.FormattingEnabled = true;
            cB_Role.Items.AddRange(new object[] { "学生", "教工" });
            cB_Role.Location = new Point(167, 36);
            cB_Role.Margin = new Padding(4, 4, 4, 4);
            cB_Role.Name = "cB_Role";
            cB_Role.Size = new Size(211, 28);
            cB_Role.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 84);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 1;
            label3.Text = "教工号/学号";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 39);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 0;
            label2.Text = "教工/学生";
            // 
            // Fm_Book_Return
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 285);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Fm_Book_Return";
            StartPosition = FormStartPosition.CenterParent;
            Text = "归还图书";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox tB_Code;
        private Label label1;
        private GroupBox groupBox2;
        private Panel panel1;
        private Button button3;
        private Button button2;
        private TextBox tB_PersonCode;
        private ComboBox cB_Role;
        private Label label3;
        private Label label2;
        private Button button1;
    }
}