using System;
using System.Windows.Forms;

namespace CourseScheduleHelper
{
    public partial class CourseEditForm : Form
    {
        private CourseDataManager dataManager;
        private Course currentCourse;
        private bool isEditMode;
        
        private Label label1;
        private TextBox txtCourseName;
        private Label label2;
        private TextBox txtTeacher;
        private Label label3;
        private TextBox txtClassroom;
        private Label label4;
        private ComboBox cboDayOfWeek;
        private Label label5;
        private NumericUpDown numStartSection;
        private Label label6;
        private NumericUpDown numEndSection;
        private Label label7;
        private TextBox txtRemarks;
        private Label label8;
        private TextBox txtCourseCode;
        private Label label9;
        private NumericUpDown numCredits;
        private Label label10;
        private ComboBox cboCourseType;
        private Button btnSave;
        private Button btnCancel;

        public CourseEditForm(CourseDataManager manager, Course course = null)
        {
            InitializeComponent();
            dataManager = manager;
            currentCourse = course;
            isEditMode = (course != null);

            InitializeDayOfWeekComboBox();
            
            if (isEditMode)
            {
                LoadCourseData();
                this.Text = "编辑课程";
            }
            else
            {
                this.Text = "添加课程";
                currentCourse = new Course();
            }
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            txtCourseName = new TextBox();
            label2 = new Label();
            txtTeacher = new TextBox();
            label3 = new Label();
            txtClassroom = new TextBox();
            label4 = new Label();
            cboDayOfWeek = new ComboBox();
            label5 = new Label();
            numStartSection = new NumericUpDown();
            label6 = new Label();
            numEndSection = new NumericUpDown();
            label7 = new Label();
            txtRemarks = new TextBox();
            label8 = new Label();
            txtCourseCode = new TextBox();
            label9 = new Label();
            numCredits = new NumericUpDown();
            label10 = new Label();
            cboCourseType = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            
            SuspendLayout();
            
            // label1
            label1.Text = "课程名称：";
            label1.Location = new System.Drawing.Point(30, 30);
            label1.AutoSize = true;
            
            // txtCourseName
            txtCourseName.Location = new System.Drawing.Point(100, 27);
            txtCourseName.Size = new System.Drawing.Size(200, 21);
            
            // label8
            label8.Text = "课程编号：";
            label8.Location = new System.Drawing.Point(30, 60);
            label8.AutoSize = true;
            
            // txtCourseCode
            txtCourseCode.Location = new System.Drawing.Point(100, 57);
            txtCourseCode.Size = new System.Drawing.Size(200, 21);
            
            // label2
            label2.Text = "授课教师：";
            label2.Location = new System.Drawing.Point(30, 90);
            label2.AutoSize = true;
            
            // txtTeacher
            txtTeacher.Location = new System.Drawing.Point(100, 87);
            txtTeacher.Size = new System.Drawing.Size(200, 21);
            
            // label3
            label3.Text = "上课教室：";
            label3.Location = new System.Drawing.Point(30, 120);
            label3.AutoSize = true;
            
            // txtClassroom
            txtClassroom.Location = new System.Drawing.Point(100, 117);
            txtClassroom.Size = new System.Drawing.Size(200, 21);
            
            // label4
            label4.Text = "星期几：";
            label4.Location = new System.Drawing.Point(30, 150);
            label4.AutoSize = true;
            
            // cboDayOfWeek
            cboDayOfWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDayOfWeek.Location = new System.Drawing.Point(100, 147);
            cboDayOfWeek.Size = new System.Drawing.Size(200, 20);
            
            // label5
            label5.Text = "开始节次：";
            label5.Location = new System.Drawing.Point(30, 180);
            label5.AutoSize = true;
            
            // numStartSection
            numStartSection.Location = new System.Drawing.Point(100, 177);
            numStartSection.Size = new System.Drawing.Size(90, 21);
            numStartSection.Minimum = 1;
            numStartSection.Maximum = 9;
            numStartSection.Value = 1;
            
            // label6
            label6.Text = "结束节次：";
            label6.Location = new System.Drawing.Point(200, 180);
            label6.AutoSize = true;
            
            // numEndSection
            numEndSection.Location = new System.Drawing.Point(270, 177);
            numEndSection.Size = new System.Drawing.Size(30, 21);
            numEndSection.Minimum = 1;
            numEndSection.Maximum = 9;
            numEndSection.Value = 1;
            
            // label9
            label9.Text = "学分：";
            label9.Location = new System.Drawing.Point(30, 210);
            label9.AutoSize = true;
            
            // numCredits
            numCredits.Location = new System.Drawing.Point(100, 207);
            numCredits.Size = new System.Drawing.Size(90, 21);
            numCredits.Minimum = 0;
            numCredits.Maximum = 10;
            numCredits.DecimalPlaces = 1;
            numCredits.Increment = 0.5m;
            numCredits.Value = 1;
            
            // label10
            label10.Text = "课程类型：";
            label10.Location = new System.Drawing.Point(200, 210);
            label10.AutoSize = true;
            
            // cboCourseType
            cboCourseType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCourseType.Location = new System.Drawing.Point(270, 207);
            cboCourseType.Size = new System.Drawing.Size(30, 20);
            cboCourseType.Items.AddRange(new object[] { "必修", "选修" });
            cboCourseType.SelectedIndex = 0;
            
            // label7
            label7.Text = "备注：";
            label7.Location = new System.Drawing.Point(30, 240);
            label7.AutoSize = true;
            
            // txtRemarks
            txtRemarks.Location = new System.Drawing.Point(100, 237);
            txtRemarks.Size = new System.Drawing.Size(200, 60);
            txtRemarks.Multiline = true;
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            
            // btnSave
            btnSave.Location = new System.Drawing.Point(100, 310);
            btnSave.Size = new System.Drawing.Size(80, 30);
            btnSave.Text = "保存";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            
            // btnCancel
            btnCancel.Location = new System.Drawing.Point(220, 310);
            btnCancel.Size = new System.Drawing.Size(80, 30);
            btnCancel.Text = "取消";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            
            // CourseEditForm
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(350, 360);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtRemarks);
            Controls.Add(label7);
            Controls.Add(cboCourseType);
            Controls.Add(label10);
            Controls.Add(numCredits);
            Controls.Add(label9);
            Controls.Add(numEndSection);
            Controls.Add(label6);
            Controls.Add(numStartSection);
            Controls.Add(label5);
            Controls.Add(cboDayOfWeek);
            Controls.Add(label4);
            Controls.Add(txtClassroom);
            Controls.Add(label3);
            Controls.Add(txtTeacher);
            Controls.Add(label2);
            Controls.Add(txtCourseCode);
            Controls.Add(label8);
            Controls.Add(txtCourseName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "编辑课程";
            ResumeLayout(false);
            PerformLayout();
        }

        private void InitializeDayOfWeekComboBox()
        {
            cboDayOfWeek.Items.Clear();
            cboDayOfWeek.Items.Add(new ComboBoxItem("周一", DayOfWeek.Monday));
            cboDayOfWeek.Items.Add(new ComboBoxItem("周二", DayOfWeek.Tuesday));
            cboDayOfWeek.Items.Add(new ComboBoxItem("周三", DayOfWeek.Wednesday));
            cboDayOfWeek.Items.Add(new ComboBoxItem("周四", DayOfWeek.Thursday));
            cboDayOfWeek.Items.Add(new ComboBoxItem("周五", DayOfWeek.Friday));
            cboDayOfWeek.Items.Add(new ComboBoxItem("周六", DayOfWeek.Saturday));
            cboDayOfWeek.Items.Add(new ComboBoxItem("周日", DayOfWeek.Sunday));
            cboDayOfWeek.SelectedIndex = 0;
        }

        private void LoadCourseData()
        {
            txtCourseName.Text = currentCourse.CourseName;
            txtCourseCode.Text = currentCourse.CourseCode;
            txtTeacher.Text = currentCourse.Teacher;
            txtClassroom.Text = currentCourse.Classroom;
            txtRemarks.Text = currentCourse.Remarks;
            numStartSection.Value = currentCourse.StartSection;
            numEndSection.Value = currentCourse.EndSection;
            numCredits.Value = currentCourse.Credits;
            cboCourseType.SelectedItem = currentCourse.CourseType;

            for (int i = 0; i < cboDayOfWeek.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)cboDayOfWeek.Items[i];
                if (item.Value == currentCourse.DayOfWeek)
                {
                    cboDayOfWeek.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            currentCourse.CourseName = txtCourseName.Text.Trim();
            currentCourse.CourseCode = txtCourseCode.Text.Trim();
            currentCourse.Teacher = txtTeacher.Text.Trim();
            currentCourse.Classroom = txtClassroom.Text.Trim();
            currentCourse.DayOfWeek = ((ComboBoxItem)cboDayOfWeek.SelectedItem).Value;
            currentCourse.StartSection = (int)numStartSection.Value;
            currentCourse.EndSection = (int)numEndSection.Value;
            currentCourse.Remarks = txtRemarks.Text.Trim();
            currentCourse.Credits = (int)numCredits.Value;
            currentCourse.CourseType = cboCourseType.SelectedItem.ToString();

            if (dataManager.CheckConflict(currentCourse))
            {
                MessageBox.Show("该时间段与现有课程冲突，请重新选择", "时间冲突", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success;
            if (isEditMode)
            {
                success = dataManager.UpdateCourse(currentCourse);
            }
            else
            {
                success = dataManager.AddCourse(currentCourse);
            }

            if (success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("保存失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("请输入课程名称", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCourseName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTeacher.Text))
            {
                MessageBox.Show("请输入授课教师", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeacher.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClassroom.Text))
            {
                MessageBox.Show("请输入上课教室", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClassroom.Focus();
                return false;
            }

            if (numStartSection.Value > numEndSection.Value)
            {
                MessageBox.Show("开始节次不能大于结束节次", "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numStartSection.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private class ComboBoxItem
        {
            public string Text { get; set; }
            public DayOfWeek Value { get; set; }

            public ComboBoxItem(string text, DayOfWeek value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
