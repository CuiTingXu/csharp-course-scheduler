namespace LibraryIS
{
    partial class Fm_Book_Cancel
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
            label2 = new Label();
            label1 = new Label();
            button3 = new Button();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(321, 126);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(96, 40);
            button2.TabIndex = 51;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(109, 126);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(96, 40);
            button1.TabIndex = 50;
            button1.Text = "作废";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tB_Code
            // 
            tB_Code.Location = new Point(105, 26);
            tB_Code.Margin = new Padding(4, 4, 4, 4);
            tB_Code.Name = "tB_Code";
            tB_Code.Size = new Size(157, 27);
            tB_Code.TabIndex = 49;
            // 
            // tB_Title
            // 
            tB_Title.Location = new Point(105, 69);
            tB_Title.Margin = new Padding(4, 4, 4, 4);
            tB_Title.Name = "tB_Title";
            tB_Title.ReadOnly = true;
            tB_Title.Size = new Size(377, 27);
            tB_Title.TabIndex = 48;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 68);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 46;
            label2.Text = "*书名";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 26);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 45;
            label1.Text = "*图书编号";
            // 
            // button3
            // 
            button3.Location = new Point(289, 19);
            button3.Margin = new Padding(4, 4, 4, 4);
            button3.Name = "button3";
            button3.Size = new Size(161, 40);
            button3.TabIndex = 52;
            button3.Text = "获取书名";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Fm_Book_Cancel
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 196);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tB_Code);
            Controls.Add(tB_Title);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Fm_Book_Cancel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "旧书作废";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private TextBox tB_Code;
        private TextBox tB_Title;
        private Label label2;
        private Label label1;
        private Button button3;
    }
}