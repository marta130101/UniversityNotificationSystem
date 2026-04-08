using System;

namespace UniversityNotificationSystem
{
    public class Course
    {
        public string CourseName { get; set; }

        public event NotificationHandler? AnnouncementPosted;

        public Course(string courseName)
        {
            CourseName = courseName;
        }

        public void PostAnnouncement(string message)
        {
            Console.WriteLine("\nNew announcement in " + CourseName + ": " + message);

            AnnouncementPosted?.Invoke(message);
        }
    }
}