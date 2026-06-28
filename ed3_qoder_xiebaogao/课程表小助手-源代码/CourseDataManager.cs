using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CourseScheduleHelper
{
    /// <summary>
    /// 课程数据管理类（本地文件存储）
    /// </summary>
    public class CourseDataManager
    {
        private List<Course> courses;
        private string dataFilePath;
        private int nextId;

        public CourseDataManager()
        {
            courses = new List<Course>();
            dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "courses.json");
            nextId = 1;
            LoadData();
        }

        public List<Course> GetAllCourses()
        {
            return new List<Course>(courses);
        }

        public Course GetCourseById(int id)
        {
            return courses.FirstOrDefault(c => c.Id == id);
        }

        public List<Course> GetCoursesByDay(DayOfWeek day)
        {
            return courses.Where(c => c.DayOfWeek == day).OrderBy(c => c.StartSection).ToList();
        }

        public bool AddCourse(Course course)
        {
            try
            {
                course.Id = nextId++;
                courses.Add(course);
                SaveData();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateCourse(Course course)
        {
            try
            {
                var existingCourse = courses.FirstOrDefault(c => c.Id == course.Id);
                if (existingCourse != null)
                {
                    existingCourse.CourseName = course.CourseName;
                    existingCourse.Teacher = course.Teacher;
                    existingCourse.Classroom = course.Classroom;
                    existingCourse.DayOfWeek = course.DayOfWeek;
                    existingCourse.StartSection = course.StartSection;
                    existingCourse.EndSection = course.EndSection;
                    existingCourse.Remarks = course.Remarks;
                    SaveData();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteCourse(int id)
        {
            try
            {
                var course = courses.FirstOrDefault(c => c.Id == id);
                if (course != null)
                {
                    courses.Remove(course);
                    SaveData();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool CheckConflict(Course course)
        {
            return courses.Any(c => c.Id != course.Id && 
                                   c.DayOfWeek == course.DayOfWeek &&
                                   ((course.StartSection >= c.StartSection && course.StartSection <= c.EndSection) ||
                                    (course.EndSection >= c.StartSection && course.EndSection <= c.EndSection) ||
                                    (course.StartSection <= c.StartSection && course.EndSection >= c.EndSection)));
        }

        private void SaveData()
        {
            try
            {   
                var data = new { Courses = courses, NextId = nextId };
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {   
                // 记录错误但不抛出异常，避免中断用户操作
                System.Diagnostics.Debug.WriteLine($"保存数据失败: {ex.Message}");
            }
        }

        private void LoadData()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    string json = File.ReadAllText(dataFilePath);
                    var data = JsonSerializer.Deserialize<DataContainer>(json);
                    if (data != null)
                    {
                        courses = data.Courses ?? new List<Course>();
                        nextId = data.NextId;
                    }
                }
                catch (Exception ex)
                {
                    // 如果数据文件损坏，初始化为空列表
                    courses = new List<Course>();
                    nextId = 1;
                    System.Diagnostics.Debug.WriteLine($"加载数据失败: {ex.Message}");
                }
            }
        }

        private class DataContainer
        {
            public List<Course> Courses { get; set; } = new List<Course>();
            public int NextId { get; set; } = 1;
        }

        public List<Course> SearchCourses(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllCourses();

            keyword = keyword.ToLower();
            return courses.Where(c => 
                c.CourseName.ToLower().Contains(keyword) ||
                c.Teacher.ToLower().Contains(keyword) ||
                c.Classroom.ToLower().Contains(keyword) ||
                c.CourseCode.ToLower().Contains(keyword)
            ).ToList();
        }

        public Dictionary<string, int> GetStatistics()
        {
            return new Dictionary<string, int>
            {
                { "总课程数", courses.Count },
                { "总学分", courses.Sum(c => c.Credits) },
                { "必修课程", courses.Count(c => c.CourseType == "必修") },
                { "选修课程", courses.Count(c => c.CourseType == "选修") }
            };
        }

        public List<Course> GetCoursesByType(string courseType)
        {
            return courses.Where(c => c.CourseType == courseType).ToList();
        }

        public bool ExportToText(string filePath)
        {
            try
            {
                var lines = new List<string>();
                lines.Add("课程表\n");
                lines.Add($"{"课程编号",-10}{"课程名称",-15}{"教师",-10}{"教室",-10}{"星期",-8}{"节次",-10}{"学分",-6}{"类型",-6}");
                lines.Add(new string('-', 80));
                
                foreach (var course in courses.OrderBy(c => c.DayOfWeek).ThenBy(c => c.StartSection))
                {
                    lines.Add($"{course.CourseCode,-10}{course.CourseName,-15}{course.Teacher,-10}{course.Classroom,-10}" +
                             $"{course.GetDayOfWeekString(),-8}{course.StartSection}-{course.EndSection,-8}{course.Credits,-6}{course.CourseType,-6}");
                }
                
                lines.Add("\n" + new string('=', 80));
                var stats = GetStatistics();
                lines.Add($"\n统计信息：");
                foreach (var stat in stats)
                {
                    lines.Add($"{stat.Key}：{stat.Value}");
                }
                
                System.IO.File.WriteAllLines(filePath, lines);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ImportFromJson(string jsonContent)
        {
            try
            {
                var data = System.Text.Json.JsonSerializer.Deserialize<DataContainer>(jsonContent);
                if (data != null && data.Courses != null)
                {
                    courses = data.Courses;
                    nextId = data.NextId;
                    SaveData();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public void ClearAllData()
        {
            courses.Clear();
            nextId = 1;
            SaveData();
        }
    }
}
