using System;

namespace CourseScheduleHelper
{
    /// <summary>
    /// 课程实体类
    /// </summary>
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string Teacher { get; set; }
        public string Classroom { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public int StartSection { get; set; }
        public int EndSection { get; set; }
        public string Remarks { get; set; }
        public string CourseCode { get; set; }
        public int Credits { get; set; }
        public string CourseType { get; set; }
        public System.Drawing.Color DisplayColor { get; set; }

        public Course()
        {
            CourseName = "";
            Teacher = "";
            Classroom = "";
            Remarks = "";
            CourseCode = "";
            Credits = 0;
            CourseType = "必修";
            DisplayColor = System.Drawing.Color.LightYellow;
        }

        public Course(int id, string courseName, string teacher, string classroom, 
                     DayOfWeek dayOfWeek, int startSection, int endSection, string remarks = "")
        {
            Id = id;
            CourseName = courseName;
            Teacher = teacher;
            Classroom = classroom;
            DayOfWeek = dayOfWeek;
            StartSection = startSection;
            EndSection = endSection;
            Remarks = remarks;
        }

        public override string ToString()
        {
            return $"{CourseName} - {Teacher} ({GetDayOfWeekString()}) 第{StartSection}-{EndSection}节 @ {Classroom}";
        }

        public string GetDayOfWeekString()
        {
            switch (DayOfWeek)
            {
                case DayOfWeek.Monday: return "周一";
                case DayOfWeek.Tuesday: return "周二";
                case DayOfWeek.Wednesday: return "周三";
                case DayOfWeek.Thursday: return "周四";
                case DayOfWeek.Friday: return "周五";
                case DayOfWeek.Saturday: return "周六";
                case DayOfWeek.Sunday: return "周日";
                default: return "";
            }
        }
    }
}
