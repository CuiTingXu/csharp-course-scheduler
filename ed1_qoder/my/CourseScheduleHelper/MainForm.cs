using System;
using System.Windows.Forms;

namespace CourseScheduleHelper
{
    public partial class MainForm : Form
    {
        private CourseManager manager = new CourseManager();
        private string dataFile = "courses.json";

        public MainForm()
        {
            InitializeComponent();
            LoadCourses();
            RefreshCourseList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbDay.SelectedItem == null) return;
            var course = new Course(
                txtName.Text,
                txtTeacher.Text,
                txtLocation.Text,
                (DayOfWeek)Enum.Parse(typeof(DayOfWeek), cmbDay.SelectedItem.ToString()),
                txtTime.Text
            );
            manager.AddCourse(course);
            RefreshCourseList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstCourses.SelectedIndex >= 0)
            {
                manager.Courses.RemoveAt(lstCourses.SelectedIndex);
                RefreshCourseList();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            manager.Save(dataFile);
            MessageBox.Show("保存成功！");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadCourses();
            RefreshCourseList();
        }

        private void LoadCourses()
        {
            manager.Load(dataFile);
        }

        private void RefreshCourseList()
        {
            lstCourses.Items.Clear();
            foreach (var course in manager.Courses)
            {
                lstCourses.Items.Add($"{course.Day} {course.Time} {course.Name} {course.Teacher} {course.Location}");
            }
        }
    }
}
