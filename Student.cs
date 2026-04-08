using System;

namespace UniversityNotificationSystem
{
    public class Student
    {
        public string Name { get; set; }
        public int Score { get; set; }
        public bool IsActive { get; set; }

        public Student(string name, int score, bool isActive)
        {
            Name = name;
            Score = score;
            IsActive = isActive;
        }

        public void ReceiveNotification(string message)
        {
            Console.WriteLine(Name + " got message: " + message);
        }
    }
}