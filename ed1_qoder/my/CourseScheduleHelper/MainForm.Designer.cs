namespace CourseScheduleHelper
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtTeacher;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.ListBox lstCourses;

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtTeacher = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lstCourses = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // txtName
            this.txtName.Location = new System.Drawing.Point(20, 20);
            this.txtName.Size = new System.Drawing.Size(120, 21);
            this.txtName.PlaceholderText = "课程名";
            // txtTeacher
            this.txtTeacher.Location = new System.Drawing.Point(160, 20);
            this.txtTeacher.Size = new System.Drawing.Size(120, 21);
            this.txtTeacher.PlaceholderText = "教师";
            // txtLocation
            this.txtLocation.Location = new System.Drawing.Point(300, 20);
            this.txtLocation.Size = new System.Drawing.Size(120, 21);
            this.txtLocation.PlaceholderText = "地点";
            // cmbDay
            this.cmbDay.Location = new System.Drawing.Point(440, 20);
            this.cmbDay.Size = new System.Drawing.Size(80, 21);
            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.Items.AddRange(new object[] {
                "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
            // txtTime
            this.txtTime.Location = new System.Drawing.Point(540, 20);
            this.txtTime.Size = new System.Drawing.Size(80, 21);
            this.txtTime.PlaceholderText = "时间";
            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(640, 20);
            this.btnAdd.Size = new System.Drawing.Size(60, 23);
            this.btnAdd.Text = "添加";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(720, 20);
            this.btnDelete.Size = new System.Drawing.Size(60, 23);
            this.btnDelete.Text = "删除";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // btnSave
            this.btnSave.Location = new System.Drawing.Point(800, 20);
            this.btnSave.Size = new System.Drawing.Size(60, 23);
            this.btnSave.Text = "保存";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnLoad
            this.btnLoad.Location = new System.Drawing.Point(880, 20);
            this.btnLoad.Size = new System.Drawing.Size(60, 23);
            this.btnLoad.Text = "加载";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // lstCourses
            this.lstCourses.Location = new System.Drawing.Point(20, 60);
            this.lstCourses.Size = new System.Drawing.Size(920, 400);
            // MainForm
            this.ClientSize = new System.Drawing.Size(960, 480);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtTeacher);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.cmbDay);
            this.Controls.Add(this.txtTime);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lstCourses);
            this.Text = "课程表小助手";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
