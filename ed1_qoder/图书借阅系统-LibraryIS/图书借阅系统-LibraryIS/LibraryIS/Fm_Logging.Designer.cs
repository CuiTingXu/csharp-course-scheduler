namespace LibraryIS
{
    partial class Fm_Logging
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
            label1 = new Label();
            label2 = new Label();
            tB_Name = new TextBox();
            tB_PWD = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 31);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 0;
            label1.Text = "用户名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 74);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 1;
            label2.Text = "密  码";
            // 
            // tB_Name
            // 
            tB_Name.Location = new Point(105, 27);
            tB_Name.Margin = new Padding(4, 4, 4, 4);
            tB_Name.Name = "tB_Name";
            tB_Name.Size = new Size(183, 27);
            tB_Name.TabIndex = 2;
            // 
            // tB_PWD
            // 
            tB_PWD.Location = new Point(105, 73);
            tB_PWD.Margin = new Padding(4, 4, 4, 4);
            tB_PWD.Name = "tB_PWD";
            tB_PWD.PasswordChar = '*';
            tB_PWD.Size = new Size(183, 27);
            tB_PWD.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(80, 124);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(96, 39);
            button1.TabIndex = 4;
            button1.Text = "登录";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(258, 124);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(96, 39);
            button2.TabIndex = 5;
            button2.Text = "取消";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(297, 73);
            button3.Margin = new Padding(4, 4, 4, 4);
            button3.Name = "button3";
            button3.Size = new Size(132, 27);
            button3.TabIndex = 6;
            button3.Text = "显示/隐藏密码";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Fm_Logging
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 187);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tB_PWD);
            Controls.Add(tB_Name);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Fm_Logging";
            StartPosition = FormStartPosition.CenterParent;
            Text = "管理员登录";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        public TextBox tB_Name;
        private TextBox tB_PWD;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}