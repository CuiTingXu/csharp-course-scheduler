namespace LibraryIS
{
    partial class Fm_Register_Stu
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
            label3 = new Label();
            label4 = new Label();
            cB_Major = new ComboBox();
            tB_Name = new TextBox();
            tB_StuCode = new TextBox();
            tB_Cellphone = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 28);
            label1.Name = "label1";
            label1.Size = new Size(32, 17);
            label1.TabIndex = 0;
            label1.Text = "专业";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 64);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 1;
            label2.Text = "姓名";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 100);
            label3.Name = "label3";
            label3.Size = new Size(32, 17);
            label3.TabIndex = 2;
            label3.Text = "学号";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 136);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 3;
            label4.Text = "联系电话";
            // 
            // cB_Major
            // 
            cB_Major.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_Major.FormattingEnabled = true;
            cB_Major.Items.AddRange(new object[] { "人工智能", "物理", "英语" });
            cB_Major.Location = new Point(95, 24);
            cB_Major.Name = "cB_Major";
            cB_Major.Size = new Size(198, 25);
            cB_Major.TabIndex = 4;
            // 
            // tB_Name
            // 
            tB_Name.Location = new Point(95, 62);
            tB_Name.Name = "tB_Name";
            tB_Name.Size = new Size(198, 23);
            tB_Name.TabIndex = 5;
            // 
            // tB_StuCode
            // 
            tB_StuCode.Location = new Point(95, 98);
            tB_StuCode.Name = "tB_StuCode";
            tB_StuCode.Size = new Size(198, 23);
            tB_StuCode.TabIndex = 6;
            tB_StuCode.KeyPress += tB_StuCode_KeyPress;
            // 
            // tB_Cellphone
            // 
            tB_Cellphone.Location = new Point(95, 134);
            tB_Cellphone.Name = "tB_Cellphone";
            tB_Cellphone.Size = new Size(198, 23);
            tB_Cellphone.TabIndex = 7;
            tB_Cellphone.KeyPress += tB_Cellphone_KeyPress;
            // 
            // button1
            // 
            button1.Location = new Point(76, 182);
            button1.Name = "button1";
            button1.Size = new Size(75, 34);
            button1.TabIndex = 8;
            button1.Text = "注册";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(206, 182);
            button2.Name = "button2";
            button2.Size = new Size(75, 34);
            button2.TabIndex = 9;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Fm_Register_Stu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 240);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tB_Cellphone);
            Controls.Add(tB_StuCode);
            Controls.Add(tB_Name);
            Controls.Add(cB_Major);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Fm_Register_Stu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "学生注册";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cB_Major;
        private TextBox tB_Name;
        private TextBox tB_StuCode;
        private TextBox tB_Cellphone;
        private Button button1;
        private Button button2;
    }
}