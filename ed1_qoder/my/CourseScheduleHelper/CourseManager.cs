using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CourseScheduleHelper
{
    public class CourseManager
    {
        public List<Course> Courses { get; private set; } = new List<Course>();

        public void AddCourse(Course course)
        {
            Courses.Add(course);
        }

        public void RemoveCourse(Course course)
        {
            Courses.Remove(course);
        }

        public List<Course> GetCoursesByDay(DayOfWeek day)
        {
            return Courses.FindAll(c => c.Day == day);
        }

        public void Save(string filePath)
        {
            var json = JsonSerializer.Serialize(Courses);
            File.WriteAllText(filePath, json);
        }

        public void Load(string filePath)
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                Courses = JsonSerializer.Deserialize<List<Course>>(json) ?? new List<Course>();
            }
        }
    }
}
