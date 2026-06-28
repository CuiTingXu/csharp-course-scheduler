namespace LibraryIS
{
    partial class Fm_Person_ReturnBook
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
            LV_ReturnBooks = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // LV_ReturnBooks
            // 
            LV_ReturnBooks.CheckBoxes = true;
            LV_ReturnBooks.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            LV_ReturnBooks.Dock = DockStyle.Fill;
            LV_ReturnBooks.FullRowSelect = true;
            LV_ReturnBooks.Location = new Point(0, 0);
            LV_ReturnBooks.Margin = new Padding(4, 4, 4, 4);
            LV_ReturnBooks.Name = "LV_ReturnBooks";
            LV_ReturnBooks.Size = new Size(478, 204);
            LV_ReturnBooks.TabIndex = 0;
            LV_ReturnBooks.UseCompatibleStateImageBehavior = false;
            LV_ReturnBooks.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "ID";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "书名";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "图书编号";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "借阅时间";
            // 
            // panel1
            // 
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 142);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(478, 62);
            panel1.TabIndex = 1;
            // 
            // button2
            // 
            button2.Location = new Point(266, 11);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(96, 41);
            button2.TabIndex = 1;
            button2.Text = "关闭";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(116, 11);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(96, 41);
            button1.TabIndex = 0;
            button1.Text = "归还";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Fm_Person_ReturnBook
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 204);
            Controls.Add(panel1);
            Controls.Add(LV_ReturnBooks);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Fm_Person_ReturnBook";
            StartPosition = FormStartPosition.CenterParent;
            Text = "借书清单";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        public ListView LV_ReturnBooks;
        private Panel panel1;
        private Button button2;
        private Button button1;
        private ColumnHeader columnHeader5;
    }
}