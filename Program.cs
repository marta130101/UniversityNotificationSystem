using System;
using System.Linq;

namespace UniversityNotificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // students
            Student s1 = new Student("Ana", 85, true);
            Student s2 = new Student("Marta", 70, true);
            Student s3 = new Student("Giorgi", 95, false);

            // course
            Course course = new Course("OOP");

            // subscribe
            course.AnnouncementPosted += s1.ReceiveNotification;
            course.AnnouncementPosted += s2.ReceiveNotification;
            course.AnnouncementPosted += s3.ReceiveNotification;

            // delegate example
            NotificationHandler handler = s1.ReceiveNotification;
            handler("test delegate message");

            // announcement
            course.PostAnnouncement("Lab deadline is tomorrow");

            // generic repository
            GenericRepository<Student> repo = new GenericRepository<Student>();
            repo.Add(s1);
            repo.Add(s2);
            repo.Add(s3);

            // lambda 1
            var activeStudents = repo.GetAll().Where(s => s.IsActive);
            Console.WriteLine("\nActive students:");
            foreach (var s in activeStudents)
            {
                Console.WriteLine(s.Name);
            }

            // lambda 2
            var highScore = repo.GetAll().Where(s => s.Score > 80);
            Console.WriteLine("\nStudents with score > 80:");
            foreach (var s in highScore)
            {
                Console.WriteLine(s.Name + " " + s.Score);
            }

            // ref example
            int total = 0;
            SumScores(repo, ref total);
            Console.WriteLine("\nTotal score: " + total);
        }

        static void SumScores(GenericRepository<Student> repo, ref int sum)
        {
            foreach (var s in repo.GetAll())
            {
                sum += s.Score;
            }
        }
    }
}