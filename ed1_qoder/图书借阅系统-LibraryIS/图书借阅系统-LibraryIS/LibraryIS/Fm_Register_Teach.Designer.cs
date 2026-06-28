namespace LibraryIS
{
    partial class Fm_Register_Teach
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
            tB_Cellphone = new TextBox();
            tB_JobCode = new TextBox();
            tB_Name = new TextBox();
            cB_Department = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(216, 170);
            button2.Name = "button2";
            button2.Size = new Size(75, 34);
            button2.TabIndex = 19;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(86, 170);
            button1.Name = "button1";
            button1.Size = new Size(75, 34);
            button1.TabIndex = 18;
            button1.Text = "注册";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tB_Cellphone
            // 
            tB_Cellphone.Location = new Point(105, 122);
            tB_Cellphone.Name = "tB_Cellphone";
            tB_Cellphone.Size = new Size(198, 23);
            tB_Cellphone.TabIndex = 17;
            tB_Cellphone.KeyPress += tB_Cellphone_KeyPress;
            // 
            // tB_JobCode
            // 
            tB_JobCode.Location = new Point(105, 86);
            tB_JobCode.Name = "tB_JobCode";
            tB_JobCode.Size = new Size(198, 23);
            tB_JobCode.TabIndex = 16;
            tB_JobCode.KeyPress += tB_JobCode_KeyPress;
            // 
            // tB_Name
            // 
            tB_Name.Location = new Point(105, 50);
            tB_Name.Name = "tB_Name";
            tB_Name.Size = new Size(198, 23);
            tB_Name.TabIndex = 15;
            // 
            // cB_Department
            // 
            cB_Department.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_Department.FormattingEnabled = true;
            cB_Department.Items.AddRange(new object[] { "人工智能学院", "数理学院", "外国语学院", "学生处", "教务处" });
            cB_Department.Location = new Point(105, 12);
            cB_Department.Name = "cB_Department";
            cB_Department.Size = new Size(198, 25);
            cB_Department.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 124);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 13;
            label4.Text = "联系电话";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 89);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 12;
            label3.Text = "教工号";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 52);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 11;
            label2.Text = "姓名";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 16);
            label1.Name = "label1";
            label1.Size = new Size(32, 17);
            label1.TabIndex = 10;
            label1.Text = "院系";
            // 
            // Fm_Register_Teach
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(357, 229);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tB_Cellphone);
            Controls.Add(tB_JobCode);
            Controls.Add(tB_Name);
            Controls.Add(cB_Department);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Fm_Register_Teach";
            StartPosition = FormStartPosition.CenterParent;
            Text = "教工注册";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private TextBox tB_Cellphone;
        private TextBox tB_JobCode;
        private TextBox tB_Name;
        private ComboBox cB_Department;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}