using EFDEMO2.Contexts;
using EFDEMO2.Entites;
using System;

namespace EFDEMO2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Insert
            //using (var context = new AppDbContext())
            //{
            //    var dep1 = new Department { Name = "Computer Science", HiringDate = DateTime.Now };
            //    var dep2 = new Department { Name = "Information Systems", HiringDate = DateTime.Now };
            //    context.Departments.AddRange(dep1, dep2);
            //    var stud1 = new Student { FName = "Ali", LName = "Hassan", Age = 21, Address = "Cairo", Department = dep1 };
            //    var stud2 = new Student { FName = "Mona", LName = "Ahmed", Age = 22, Address = "Giza", Department = dep2 };
            //    context.Students.AddRange(stud1, stud2);
            //    var topic1 = new Topic { Name = "Databases" };
            //    var topic2 = new Topic { Name = "Programming" };
            //    context.Topics.AddRange(topic1, topic2);
            //    var course1 = new Course { Name = "SQL Basics", Duration = 30, Description = "Learn SQL", Topic = topic1 };
            //    var course2 = new Course { Name = "C# OOP", Duration = 40, Description = "Learn OOP in C#", Topic = topic2 };
            //    context.Courses.AddRange(course1, course2);
            //    var inst1 = new Instructor { Name = "Dr. Samir", Salary = 8000, Address = "Alex", HourRate = 200, Bonus = 500, Department = dep1 };
            //    context.Instructors.Add(inst1);
            //    var sc1 = new Stud_Course { Student = stud1, Course = course1 };
            //    var sc2 = new Stud_Course { Student = stud2, Course = course2 };
            //    context.Stud_Courses.AddRange(sc1, sc2);
            //    var ci1 = new Course_Inst { Instructor = inst1, Course = course1 };
            //    var ci2 = new Course_Inst { Instructor = inst1, Course = course2 };
            //    context.Course_Insts.AddRange(ci1, ci2);
            //    context.SaveChanges();

            //} 
            #endregion
            using (var context = new AppDbContext())
            {
                //
                #region  Read
                //   Read
                //var students = context.Students.ToList();
                //foreach (var s in students)
                //    Console.WriteLine($"{s.FName} {s.LName}");

                #endregion

                #region //Update
                //Update
                //var student = context.Students.First();
                //student.Address = "Alexandria";
                //context.SaveChanges(); 

                #endregion
                #region Delete
                //Delete
                //var student = context.Students.First();
                //context.Students.Remove(student);
                //context.SaveChanges(); 
                #endregion

            }
        }
    }
}