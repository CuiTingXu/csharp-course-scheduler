namespace LibraryIS
{
    partial class Fm_Person_Cancel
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
            tB_Name = new TextBox();
            cB_Class = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(204, 136);
            button2.Name = "button2";
            button2.Size = new Size(75, 34);
            button2.TabIndex = 29;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(74, 136);
            button1.Name = "button1";
            button1.Size = new Size(75, 34);
            button1.TabIndex = 28;
            button1.Text = "注销";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tB_Code
            // 
            tB_Code.Location = new Point(103, 93);
            tB_Code.Name = "tB_Code";
            tB_Code.Size = new Size(198, 23);
            tB_Code.TabIndex = 26;
            // 
            // tB_Name
            // 
            tB_Name.Location = new Point(103, 57);
            tB_Name.Name = "tB_Name";
            tB_Name.Size = new Size(198, 23);
            tB_Name.TabIndex = 25;
            // 
            // cB_Class
            // 
            cB_Class.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_Class.FormattingEnabled = true;
            cB_Class.Items.AddRange(new object[] { "学生", "教工" });
            cB_Class.Location = new Point(103, 19);
            cB_Class.Name = "cB_Class";
            cB_Class.Size = new Size(198, 25);
            cB_Class.TabIndex = 24;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 93);
            label3.Name = "label3";
            label3.Size = new Size(73, 17);
            label3.TabIndex = 22;
            label3.Text = "教工号/学号";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 59);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 21;
            label2.Text = "姓名";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 23);
            label1.Name = "label1";
            label1.Size = new Size(32, 17);
            label1.TabIndex = 20;
            label1.Text = "类型";
            // 
            // Fm_Person_Cancel
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(335, 189);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tB_Code);
            Controls.Add(tB_Name);
            Controls.Add(cB_Class);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Fm_Person_Cancel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "借阅人注销";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private TextBox tB_Code;
        private TextBox tB_Name;
        private ComboBox cB_Class;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}