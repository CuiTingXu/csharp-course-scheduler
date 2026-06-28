using System;

namespace CourseScheduleHelper
{
    public class Course
    {
        public string Name { get; set; }
        public string Teacher { get; set; }
        public string Location { get; set; }
        public DayOfWeek Day { get; set; }
        public string Time { get; set; }

        public Course(string name, string teacher, string location, DayOfWeek day, string time)
        {
            Name = name;
            Teacher = teacher;
            Location = location;
            Day = day;
            Time = time;
        }
    }
}
