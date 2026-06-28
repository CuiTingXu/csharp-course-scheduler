namespace LibraryIS
{
    partial class Fm_Person_Query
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
            components = new System.ComponentModel.Container();
            TSMI_Selected = new ToolStripMenuItem();
            TSMI_ReturnBook = new ToolStripMenuItem();
            cMS_LV = new ContextMenuStrip(components);
            TSMI_QueryBook = new ToolStripMenuItem();
            columnHeader5 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            LV_Persons = new ListView();
            label_Notice = new Label();
            button2 = new Button();
            button1 = new Button();
            tB_Code = new TextBox();
            tB_Name = new TextBox();
            cB_Role = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            panel1 = new Panel();
            cMS_LV.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // TSMI_Selected
            // 
            TSMI_Selected.Name = "TSMI_Selected";
            TSMI_Selected.Size = new Size(153, 24);
            TSMI_Selected.Text = "选中借阅人";
            TSMI_Selected.Click += TSMI_Selected_Click;
            // 
            // TSMI_ReturnBook
            // 
            TSMI_ReturnBook.Name = "TSMI_ReturnBook";
            TSMI_ReturnBook.Size = new Size(153, 24);
            TSMI_ReturnBook.Text = "还书";
            TSMI_ReturnBook.Click += TSMI_ReturnBook_Click;
            // 
            // cMS_LV
            // 
            cMS_LV.ImageScalingSize = new Size(20, 20);
            cMS_LV.Items.AddRange(new ToolStripItem[] { TSMI_ReturnBook, TSMI_QueryBook, TSMI_Selected });
            cMS_LV.Name = "cMS_LV";
            cMS_LV.Size = new Size(154, 76);
            // 
            // TSMI_QueryBook
            // 
            TSMI_QueryBook.Name = "TSMI_QueryBook";
            TSMI_QueryBook.Size = new Size(153, 24);
            TSMI_QueryBook.Text = "借书";
            TSMI_QueryBook.Click += TSMI_QueryBook_Click;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "可借阅数";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "已借阅数";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "教工号/学号";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "姓名";
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ID";
            // 
            // LV_Persons
            // 
            LV_Persons.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            LV_Persons.Dock = DockStyle.Fill;
            LV_Persons.FullRowSelect = true;
            LV_Persons.Location = new Point(0, 128);
            LV_Persons.Margin = new Padding(4, 4, 4, 4);
            LV_Persons.Name = "LV_Persons";
            LV_Persons.Size = new Size(687, 146);
            LV_Persons.TabIndex = 5;
            LV_Persons.UseCompatibleStateImageBehavior = false;
            LV_Persons.View = View.Details;
            LV_Persons.MouseDown += LV_Persons_MouseDown;
            // 
            // label_Notice
            // 
            label_Notice.AutoSize = true;
            label_Notice.ForeColor = Color.IndianRed;
            label_Notice.Location = new Point(31, 18);
            label_Notice.Margin = new Padding(4, 0, 4, 0);
            label_Notice.Name = "label_Notice";
            label_Notice.Size = new Size(615, 20);
            label_Notice.TabIndex = 0;
            label_Notice.Text = "注：1、学生可借阅5本书，教工可借阅8本；2、【右键】可查阅已借书清单或选中借阅人。";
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
            // tB_Code
            // 
            tB_Code.Location = new Point(147, 79);
            tB_Code.Margin = new Padding(4, 4, 4, 4);
            tB_Code.Name = "tB_Code";
            tB_Code.Size = new Size(154, 27);
            tB_Code.TabIndex = 5;
            // 
            // tB_Name
            // 
            tB_Name.Location = new Point(147, 46);
            tB_Name.Margin = new Padding(4, 4, 4, 4);
            tB_Name.Name = "tB_Name";
            tB_Name.Size = new Size(154, 27);
            tB_Name.TabIndex = 4;
            // 
            // cB_Role
            // 
            cB_Role.FormattingEnabled = true;
            cB_Role.Items.AddRange(new object[] { "学生", "教工" });
            cB_Role.Location = new Point(147, 11);
            cB_Role.Margin = new Padding(4, 4, 4, 4);
            cB_Role.Name = "cB_Role";
            cB_Role.Size = new Size(154, 28);
            cB_Role.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 82);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 2;
            label3.Text = "教工号/学号";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(84, 48);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 1;
            label2.Text = "姓名";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 14);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "教工/学生";
            // 
            // panel2
            // 
            panel2.Controls.Add(label_Notice);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 274);
            panel2.Margin = new Padding(4, 4, 4, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(687, 53);
            panel2.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(tB_Code);
            panel1.Controls.Add(tB_Name);
            panel1.Controls.Add(cB_Role);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(687, 128);
            panel1.TabIndex = 3;
            // 
            // Fm_Person_Query
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 327);
            Controls.Add(LV_Persons);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Fm_Person_Query";
            StartPosition = FormStartPosition.CenterParent;
            Text = "查找借阅人";
            Load += Fm_Person_Query_Load;
            Shown += Fm_Person_Query_Shown;
            cMS_LV.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolStripMenuItem TSMI_Selected;
        private ToolStripMenuItem TSMI_ReturnBook;
        private ContextMenuStrip cMS_LV;
        private ToolStripMenuItem TSMI_QueryBook;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader1;
        private ListView LV_Persons;
        private Label label_Notice;
        private Button button2;
        private Button button1;
        private TextBox tB_Code;
        private TextBox tB_Name;
        private ComboBox cB_Role;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private Panel panel1;
    }
}