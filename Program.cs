
using System;

namespace CodeFirstStudent
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new StudentContext())
            {
                Student student = new Student()
                {
                    StudentName = "John Smith",
                    StudentAddress = "Ontario, Canada"
                };

                db.Students.Add(student);
                db.SaveChanges();

                Console.WriteLine("Student saved successfully!");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
