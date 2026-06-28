using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CourseScheduleHelper
{
    public partial class MainForm : Form
    {
        private CourseDataManager dataManager;
        private TabControl tabControl;
        private TabPage tabPageList;
        private TabPage tabPageSchedule;
        private DataGridView dgvCourses;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnExport;
        private Button btnStatistics;
        private Button btnClearAll;
        private Button btnRefresh;
        private TextBox txtSearch;
        private TableLayoutPanel tableLayoutPanel;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusLabel;

        public MainForm()
        {
            InitializeComponent();
            dataManager = new CourseDataManager();
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabPageList = new TabPage();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            btnSearch = new Button();
            btnExport = new Button();
            btnStatistics = new Button();
            btnClearAll = new Button();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            dgvCourses = new DataGridView();
            tabPageSchedule = new TabPage();
            tableLayoutPanel = new TableLayoutPanel();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            
            SuspendLayout();
            
            // tabControl
            tabControl.Controls.Add(tabPageList);
            tabControl.Controls.Add(tabPageSchedule);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(900, 550);
            
            // tabPageList
            tabPageList.Controls.Add(btnRefresh);
            tabPageList.Controls.Add(btnClearAll);
            tabPageList.Controls.Add(btnStatistics);
            tabPageList.Controls.Add(btnExport);
            tabPageList.Controls.Add(btnSearch);
            tabPageList.Controls.Add(txtSearch);
            tabPageList.Controls.Add(btnDelete);
            tabPageList.Controls.Add(btnEdit);
            tabPageList.Controls.Add(btnAdd);
            tabPageList.Controls.Add(dgvCourses);
            tabPageList.Text = "课程列表";
            tabPageList.Padding = new Padding(3);
            
            // txtSearch
            txtSearch.Location = new Point(6, 9);
            txtSearch.Size = new Size(150, 21);
            txtSearch.PlaceholderText = "搜索课程/教师...";
            
            // btnSearch
            btnSearch.Location = new Point(162, 6);
            btnSearch.Size = new Size(60, 30);
            btnSearch.Text = "搜索";
            btnSearch.Click += btnSearch_Click;
            
            // btnAdd
            btnAdd.Location = new Point(230, 6);
            btnAdd.Size = new Size(60, 30);
            btnAdd.Text = "添加";
            btnAdd.Click += btnAdd_Click;
            
            // btnEdit
            btnEdit.Location = new Point(296, 6);
            btnEdit.Size = new Size(60, 30);
            btnEdit.Text = "编辑";
            btnEdit.Click += btnEdit_Click;
            
            // btnDelete
            btnDelete.Location = new Point(362, 6);
            btnDelete.Size = new Size(60, 30);
            btnDelete.Text = "删除";
            btnDelete.Click += btnDelete_Click;
            
            // btnExport
            btnExport.Location = new Point(428, 6);
            btnExport.Size = new Size(75, 30);
            btnExport.Text = "导出表格";
            btnExport.Click += btnExport_Click;
            
            // btnStatistics
            btnStatistics.Location = new Point(509, 6);
            btnStatistics.Size = new Size(75, 30);
            btnStatistics.Text = "统计信息";
            btnStatistics.Click += btnStatistics_Click;
            
            // btnClearAll
            btnClearAll.Location = new Point(590, 6);
            btnClearAll.Size = new Size(75, 30);
            btnClearAll.Text = "清空数据";
            btnClearAll.Click += btnClearAll_Click;
            
            // btnRefresh
            btnRefresh.Location = new Point(671, 6);
            btnRefresh.Size = new Size(60, 30);
            btnRefresh.Text = "刷新";
            btnRefresh.Click += btnRefresh_Click;
            
            // dgvCourses
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.Location = new Point(6, 42);
            dgvCourses.Size = new Size(880, 476);
            dgvCourses.ReadOnly = true;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.DoubleClick += dgvCourses_DoubleClick;
            
            // tabPageSchedule
            tabPageSchedule.Controls.Add(tableLayoutPanel);
            tabPageSchedule.Text = "课程表";
            tabPageSchedule.Padding = new Padding(3);
            
            // tableLayoutPanel
            tableLayoutPanel.ColumnCount = 6;
            tableLayoutPanel.RowCount = 6;
            tableLayoutPanel.Dock = DockStyle.Fill;
            
            // statusStrip
            statusStrip.Items.Add(toolStripStatusLabel);
            statusStrip.Location = new Point(0, 550);
            statusStrip.Size = new Size(900, 22);
            
            // toolStripStatusLabel
            toolStripStatusLabel.Text = "就绪";
            
            // 添加作者信息标签
            ToolStripStatusLabel authorLabel = new ToolStripStatusLabel();
            authorLabel.Text = "开发者：朴冠宇 计嘉成 梁汉铎";
            authorLabel.BorderSides = ToolStripStatusLabelBorderSides.Left;
            authorLabel.Spring = true;
            authorLabel.TextAlign = ContentAlignment.MiddleRight;
            statusStrip.Items.Add(authorLabel);
            
            // MainForm
            ClientSize = new Size(900, 572);
            Controls.Add(tabControl);
            Controls.Add(statusStrip);
            Text = "课程表小助手";
            StartPosition = FormStartPosition.CenterScreen;
            Load += MainForm_Load;
            
            ResumeLayout(false);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeDataGridView();
            LoadCourseList();
            BuildScheduleTable();
            toolStripStatusLabel.Text = "就绪";
        }

        private void InitializeDataGridView()
        {
            dgvCourses.AutoGenerateColumns = false;
            dgvCourses.Columns.Clear();

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "编号",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CourseName",
                HeaderText = "课程名称",
                DataPropertyName = "CourseName",
                Width = 120
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Teacher",
                HeaderText = "教师",
                DataPropertyName = "Teacher",
                Width = 80
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Classroom",
                HeaderText = "教室",
                DataPropertyName = "Classroom",
                Width = 80
            });

            DataGridViewTextBoxColumn dayColumn = new DataGridViewTextBoxColumn
            {
                Name = "DayOfWeek",
                HeaderText = "星期",
                DataPropertyName = "DayOfWeek",
                Width = 60
            };
            dgvCourses.Columns.Add(dayColumn);

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StartSection",
                HeaderText = "开始节次",
                DataPropertyName = "StartSection",
                Width = 70
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EndSection",
                HeaderText = "结束节次",
                DataPropertyName = "EndSection",
                Width = 70
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Remarks",
                HeaderText = "备注",
                DataPropertyName = "Remarks",
                Width = 120
            });

            dgvCourses.CellFormatting += DgvCourses_CellFormatting;
        }

        private void DgvCourses_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCourses.Columns[e.ColumnIndex].Name == "DayOfWeek" && e.Value != null)
            {
                DayOfWeek day = (DayOfWeek)e.Value;
                Course tempCourse = new Course();
                tempCourse.DayOfWeek = day;
                e.Value = tempCourse.GetDayOfWeekString();
                e.FormattingApplied = true;
            }
        }

        private void LoadCourseList()
        {
            List<Course> courses = dataManager.GetAllCourses();
            dgvCourses.DataSource = null;
            dgvCourses.DataSource = courses;
            toolStripStatusLabel.Text = $"共 {courses.Count} 门课程";
        }

        private void BuildScheduleTable()
        {
            tableLayoutPanel.Controls.Clear();
            tableLayoutPanel.RowCount = 10;
            tableLayoutPanel.ColumnCount = 6;

            // 设置列宽和行高
            tableLayoutPanel.ColumnStyles.Clear();
            tableLayoutPanel.RowStyles.Clear();
            
            for (int i = 0; i < 6; i++)
            {
                if (i == 0)
                {
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
                }
                else
                {
                    tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
                }
            }
            
            for (int i = 0; i < 10; i++)
            {
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            }

            // 表头
            string[] headers = { "时间段", "周一", "周二", "周三", "周四", "周五" };
            for (int i = 0; i < headers.Length; i++)
            {
                Label label = new Label
                {
                    Text = headers[i],
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    BackColor = Color.LightBlue,
                    Font = new Font("微软雅黑", 9, FontStyle.Bold),
                    Margin = new Padding(1)
                };
                tableLayoutPanel.Controls.Add(label, i, 0);
            }

            // 定义时间段和节次对应关系
            var timeSlots = new[]
            {
                ("上午1节", 1),
                ("上午2节", 2),
                ("上午3节", 3),
                ("上午4节", 4),
                ("下午1节", 5),
                ("下午2节", 6),
                ("下午3节", 7),
                ("晚上1节", 8),
                ("晚上2节", 9)
            };

            for (int row = 0; row < timeSlots.Length; row++)
            {
                var (timeLabel, section) = timeSlots[row];
                
                // 时间段标签
                Color bgColor;
                if (section <= 4)
                    bgColor = Color.FromArgb(255, 250, 205); // 浅黄色 - 上午
                else if (section <= 7)
                    bgColor = Color.FromArgb(240, 255, 240); // 浅绿色 - 下午
                else
                    bgColor = Color.FromArgb(230, 230, 250); // 浅紫色 - 晚上
                
                Label sectionLabel = new Label
                {
                    Text = timeLabel,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    BackColor = bgColor,
                    Font = new Font("微软雅黑", 8.5F),
                    Margin = new Padding(1),
                    BorderStyle = BorderStyle.FixedSingle
                };
                tableLayoutPanel.Controls.Add(sectionLabel, 0, row + 1);

                // 每天的课程
                for (int day = 1; day <= 5; day++)
                {
                    DayOfWeek dayOfWeek = (DayOfWeek)day;
                    List<Course> courses = dataManager.GetCoursesByDay(dayOfWeek);
                    
                    string courseInfo = "";
                    Color cellBackColor = Color.White;
                    
                    foreach (var course in courses)
                    {
                        if (section >= course.StartSection && section <= course.EndSection)
                        {
                            courseInfo = $"{course.CourseName}\n{course.Teacher}\n{course.Classroom}";
                            cellBackColor = Color.LightYellow;
                            break;
                        }
                    }

                    Label courseLabel = new Label
                    {
                        Text = courseInfo,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill,
                        BackColor = cellBackColor,
                        BorderStyle = BorderStyle.FixedSingle,
                        Font = new Font("微软雅黑", 8),
                        Margin = new Padding(1),
                        AutoSize = false
                    };
                    tableLayoutPanel.Controls.Add(courseLabel, day, row + 1);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CourseEditForm editForm = new CourseEditForm(dataManager);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadCourseList();
                BuildScheduleTable();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要编辑的课程", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Course selectedCourse = dgvCourses.SelectedRows[0].DataBoundItem as Course;
            if (selectedCourse != null)
            {
                CourseEditForm editForm = new CourseEditForm(dataManager, selectedCourse);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCourseList();
                    BuildScheduleTable();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要删除的课程", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Course selectedCourse = dgvCourses.SelectedRows[0].DataBoundItem as Course;
            if (selectedCourse != null)
            {
                DialogResult result = MessageBox.Show($"确定要删除课程 {selectedCourse.CourseName} 吗？", 
                    "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    if (dataManager.DeleteCourse(selectedCourse.Id))
                    {
                        MessageBox.Show("删除成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCourseList();
                        BuildScheduleTable();
                    }
                    else
                    {
                        MessageBox.Show("删除失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            List<Course> results = dataManager.SearchCourses(keyword);
            dgvCourses.DataSource = null;
            dgvCourses.DataSource = results;
            toolStripStatusLabel.Text = $"搜索到 {results.Count} 门课程";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "文本文件|*.txt",
                Title = "导出课程表",
                FileName = $"课程表_{DateTime.Now:yyyyMMdd}.txt"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                if (dataManager.ExportToText(saveDialog.FileName))
                {
                    MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("导出失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            var stats = dataManager.GetStatistics();
            string message = "课程统计信息：\n\n";
            foreach (var stat in stats)
            {
                message += $"{stat.Key}：{stat.Value}\n";
            }
            MessageBox.Show(message, "统计信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvCourses_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count > 0)
            {
                Course selectedCourse = dgvCourses.SelectedRows[0].DataBoundItem as Course;
                if (selectedCourse != null)
                {
                    CourseEditForm editForm = new CourseEditForm(dataManager, selectedCourse);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadCourseList();
                        BuildScheduleTable();
                    }
                }
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("确定要清空所有课程数据吗？\n此操作不可恢复！", 
                "警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                dataManager.ClearAllData();
                LoadCourseList();
                BuildScheduleTable();
                MessageBox.Show("数据已清空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCourseList();
            BuildScheduleTable();
            txtSearch.Clear();
            toolStripStatusLabel.Text = "已刷新";
        }
    }
}
