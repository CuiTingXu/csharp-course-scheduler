namespace LibraryIS
{
    partial class Fm_Book_Borrow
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
            tB_Author = new TextBox();
            tB_Code = new TextBox();
            button1 = new Button();
            button2 = new Button();
            panel1 = new Panel();
            tB_Title = new TextBox();
            label_4 = new Label();
            panel2 = new Panel();
            LV_Books = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 14);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 0;
            label1.Text = "书名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 48);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 1;
            label2.Text = "作者";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 82);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 2;
            label3.Text = "图书编号";
            // 
            // tB_Author
            // 
            tB_Author.Location = new Point(138, 47);
            tB_Author.Margin = new Padding(4, 4, 4, 4);
            tB_Author.Name = "tB_Author";
            tB_Author.Size = new Size(228, 27);
            tB_Author.TabIndex = 4;
            // 
            // tB_Code
            // 
            tB_Code.Location = new Point(138, 82);
            tB_Code.Margin = new Padding(4, 4, 4, 4);
            tB_Code.Name = "tB_Code";
            tB_Code.Size = new Size(228, 27);
            tB_Code.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(535, 12);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(96, 40);
            button1.TabIndex = 6;
            button1.Text = "查询";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(535, 69);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(96, 40);
            button2.TabIndex = 7;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(tB_Title);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(tB_Code);
            panel1.Controls.Add(tB_Author);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(660, 128);
            panel1.TabIndex = 6;
            // 
            // tB_Title
            // 
            tB_Title.Location = new Point(138, 12);
            tB_Title.Margin = new Padding(4, 4, 4, 4);
            tB_Title.Name = "tB_Title";
            tB_Title.Size = new Size(358, 27);
            tB_Title.TabIndex = 8;
            // 
            // label_4
            // 
            label_4.AutoSize = true;
            label_4.ForeColor = Color.IndianRed;
            label_4.Location = new Point(31, 18);
            label_4.Margin = new Padding(4, 0, 4, 0);
            label_4.Name = "label_4";
            label_4.Size = new Size(210, 20);
            label_4.TabIndex = 0;
            label_4.Text = "双击书目，可完成借阅/归还！";
            // 
            // panel2
            // 
            panel2.Controls.Add(label_4);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 283);
            panel2.Margin = new Padding(4, 4, 4, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(660, 53);
            panel2.TabIndex = 7;
            // 
            // LV_Books
            // 
            LV_Books.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            LV_Books.Dock = DockStyle.Fill;
            LV_Books.FullRowSelect = true;
            LV_Books.Location = new Point(0, 128);
            LV_Books.Margin = new Padding(4, 4, 4, 4);
            LV_Books.Name = "LV_Books";
            LV_Books.Size = new Size(660, 155);
            LV_Books.TabIndex = 8;
            LV_Books.UseCompatibleStateImageBehavior = false;
            LV_Books.View = View.Details;
            LV_Books.SelectedIndexChanged += LV_Books_SelectedIndexChanged;
            LV_Books.DoubleClick += LV_Books_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ID";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "书名";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "图书编号";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "作者";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "可借阅";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "借阅时间";
            // 
            // Fm_Book_Borrow
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 336);
            Controls.Add(LV_Books);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Fm_Book_Borrow";
            StartPosition = FormStartPosition.CenterParent;
            Text = "借阅图书";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tB_Author;
        private TextBox tB_Code;
        private Button button1;
        private Button button2;
        private Panel panel1;
        private Label label_4;
        private Panel panel2;
        private TextBox tB_Title;
        private ListView LV_Books;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}