namespace LibraryIS
{
    partial class Fm_DB_ShowTables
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            LV_Books = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            tabPage2 = new TabPage();
            LV_Students = new ListView();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            tabPage3 = new TabPage();
            LV_Teachers = new ListView();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader12 = new ColumnHeader();
            columnHeader13 = new ColumnHeader();
            tabPage4 = new TabPage();
            LV_BRs = new ListView();
            columnHeader14 = new ColumnHeader();
            columnHeader15 = new ColumnHeader();
            columnHeader16 = new ColumnHeader();
            columnHeader17 = new ColumnHeader();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(516, 226);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(LV_Books);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4);
            tabPage1.Size = new Size(508, 193);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "图书表";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // LV_Books
            // 
            LV_Books.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            LV_Books.Dock = DockStyle.Fill;
            LV_Books.Location = new Point(4, 4);
            LV_Books.Margin = new Padding(4);
            LV_Books.Name = "LV_Books";
            LV_Books.Size = new Size(500, 185);
            LV_Books.TabIndex = 0;
            LV_Books.UseCompatibleStateImageBehavior = false;
            LV_Books.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "图书编号";
            columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "书名";
            columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "作者";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "价格";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "状态";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(LV_Students);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4);
            tabPage2.Size = new Size(508, 193);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "学生表";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // LV_Students
            // 
            LV_Students.Columns.AddRange(new ColumnHeader[] { columnHeader6, columnHeader7, columnHeader8, columnHeader9 });
            LV_Students.Dock = DockStyle.Fill;
            LV_Students.Location = new Point(4, 4);
            LV_Students.Margin = new Padding(4);
            LV_Students.Name = "LV_Students";
            LV_Students.Size = new Size(500, 185);
            LV_Students.TabIndex = 0;
            LV_Students.UseCompatibleStateImageBehavior = false;
            LV_Students.View = View.Details;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "学号";
            columnHeader6.Width = 100;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "姓名";
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "专业";
            columnHeader8.Width = 100;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "联系电话";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(LV_Teachers);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Margin = new Padding(4);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(508, 193);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "教工表";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // LV_Teachers
            // 
            LV_Teachers.Columns.AddRange(new ColumnHeader[] { columnHeader10, columnHeader11, columnHeader12, columnHeader13 });
            LV_Teachers.Dock = DockStyle.Fill;
            LV_Teachers.Location = new Point(0, 0);
            LV_Teachers.Margin = new Padding(4);
            LV_Teachers.Name = "LV_Teachers";
            LV_Teachers.Size = new Size(508, 193);
            LV_Teachers.TabIndex = 1;
            LV_Teachers.UseCompatibleStateImageBehavior = false;
            LV_Teachers.View = View.Details;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "教工号";
            columnHeader10.Width = 100;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "姓名";
            // 
            // columnHeader12
            // 
            columnHeader12.Text = "院系";
            columnHeader12.Width = 100;
            // 
            // columnHeader13
            // 
            columnHeader13.Text = "联系电话";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(LV_BRs);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Margin = new Padding(4);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(508, 193);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "借阅记录表";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // LV_BRs
            // 
            LV_BRs.Columns.AddRange(new ColumnHeader[] { columnHeader14, columnHeader15, columnHeader16, columnHeader17 });
            LV_BRs.Dock = DockStyle.Fill;
            LV_BRs.Location = new Point(0, 0);
            LV_BRs.Margin = new Padding(4);
            LV_BRs.Name = "LV_BRs";
            LV_BRs.Size = new Size(508, 193);
            LV_BRs.TabIndex = 1;
            LV_BRs.UseCompatibleStateImageBehavior = false;
            LV_BRs.View = View.Details;
            // 
            // columnHeader14
            // 
            columnHeader14.Text = "借阅人编号";
            columnHeader14.Width = 100;
            // 
            // columnHeader15
            // 
            columnHeader15.Text = "图书ID";
            columnHeader15.Width = 100;
            // 
            // columnHeader16
            // 
            columnHeader16.Text = "借阅日期";
            columnHeader16.Width = 150;
            // 
            // columnHeader17
            // 
            columnHeader17.Text = "归还日期";
            columnHeader17.Width = 150;
            // 
            // panel1
            // 
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 162);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(516, 64);
            panel1.TabIndex = 1;
            // 
            // button2
            // 
            button2.ForeColor = Color.IndianRed;
            button2.Location = new Point(292, 9);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(96, 40);
            button2.TabIndex = 1;
            button2.Text = "清空库";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(117, 9);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(96, 40);
            button1.TabIndex = 0;
            button1.Text = "关闭";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Fm_DB_ShowTables
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(516, 226);
            Controls.Add(panel1);
            Controls.Add(tabControl1);
            Margin = new Padding(4);
            Name = "Fm_DB_ShowTables";
            StartPosition = FormStartPosition.CenterParent;
            Text = "管理数据库表";
            Load += Fm_DB_ShowTables_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ListView LV_Books;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ListView LV_Students;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ListView LV_Teachers;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader12;
        private ColumnHeader columnHeader13;
        private ListView LV_BRs;
        private ColumnHeader columnHeader14;
        private ColumnHeader columnHeader15;
        private ColumnHeader columnHeader16;
        private ColumnHeader columnHeader17;
        private Panel panel1;
        private Button button2;
        private Button button1;
    }
}