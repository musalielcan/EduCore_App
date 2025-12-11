// Student,Group,Teacher classlarin yaradin.
// Propertylerinizi isteylerinize uygun doldura bilersiniz.
// EFcore istifade ederek db ve tabelerinizi yaradib,
// her biri ucun CRUD emeliyyatlarin Console Appiniz ile yazin

using Azure;
using EduCore.DAL;
using EduCore.Models;
using Microsoft.EntityFrameworkCore;

namespace EduCore
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new AppDbContext())
            {
                // Ensure database and tables are created
                db.Database.EnsureCreated();
            }


            while (true)
            {
                Console.WriteLine("\n--- School Console App (EF Core + SQLite) ---");
                Console.WriteLine("1. Students CRUD");
                Console.WriteLine("2. Groups CRUD");
                Console.WriteLine("3. Teachers CRUD");
                Console.WriteLine("0. Exit");
                Console.Write("Select: ");
                var choice = Console.ReadLine();


                switch (choice)
                {
                    case "1": StudentsMenu(); break;
                    case "2": GroupsMenu(); break;
                    case "3": TeachersMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }


        static void StudentsMenu()
        {
            while (true)
            {
                Console.WriteLine("\n-- Students --");
                Console.WriteLine("1. Create Student");
                Console.WriteLine("2. List Students");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");
                var c = Console.ReadLine();
                switch (c)
                {
                    case "1": CreateStudent(); break;
                    case "2": ListStudents(); break;
                    case "3": UpdateStudent(); break;
                    case "4": DeleteStudent(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid"); break;
                }
            }
        }

        static void GroupsMenu()
        {
            while (true)
            {
                Console.WriteLine("\n-- Groups --");
                Console.WriteLine("1. Create Group");
                Console.WriteLine("2. List Groups");
                Console.WriteLine("3. Update Group");
                Console.WriteLine("4. Delete Group");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");
                var c = Console.ReadLine();
                switch (c)
                {
                    case "1": CreateGroup(); break;
                    case "2": ListGroups(); break;
                    case "3": UpdateGroup(); break;
                    case "4": DeleteGroup(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid"); break;
                }
            }
        }


        static void TeachersMenu()
        {
            while (true)
            {
                Console.WriteLine("\n-- Teachers --");
                Console.WriteLine("1. Create Teacher");
                Console.WriteLine("2. List Teachers");
                Console.WriteLine("3. Update Teacher");
                Console.WriteLine("4. Delete Teacher");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");
                var c = Console.ReadLine();
                switch (c)
                {
                    case "1": CreateTeacher(); break;
                    case "2": ListTeachers(); break;
                    case "3": UpdateTeacher(); break;
                    case "4": DeleteTeacher(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid"); break;
                }
            }
        }


        // Student CRUD impl
        static void CreateStudent()
        {
            Console.Write("First name: ");
            var fn = Console.ReadLine();
            Console.Write("Last name: ");
            var ln = Console.ReadLine();
            Console.Write("Age: ");
            var ageStr = Console.ReadLine();
            int.TryParse(ageStr, out var age);
            Console.Write("GroupId (or empty): ");
            var gidStr = Console.ReadLine();
            int? gid = null;
            if (int.TryParse(gidStr, out var tmp)) gid = tmp;


            using (var db = new AppDbContext())
            {
                var s = new Student { FirstName = fn, LastName = ln, Age = age, GroupId = gid };
                db.Students.Add(s);
                db.SaveChanges();
                Console.WriteLine($"Student created with Id = {s.Id}");
            }
        }


        static void ListStudents()
        {
            using (var db = new AppDbContext())
            {
                var list = db.Students.Include(s => s.Group).ToList();
                Console.WriteLine("\nId | FirstName LastName | Age | Group");
                foreach (var s in list)
                {
                    Console.WriteLine($"{s.Id} | {s.FirstName} {s.LastName} | {s.Age} | {(s.Group != null ? s.Group.Name : "(none)")}");
                }
            }
        }


        static void UpdateStudent()
        {
            Console.Write("Student Id to update: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using (var db = new AppDbContext())
            {
                var s = db.Students.Find(id);
                if (s == null) { Console.WriteLine("Not found"); return; }
                Console.Write($"First name ({s.FirstName}): "); var fn = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(fn)) s.FirstName = fn;
                Console.Write($"Last name ({s.LastName}): "); var ln = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ln)) s.LastName = ln;
                Console.Write($"Age ({s.Age}): "); var ageStr = Console.ReadLine(); if (int.TryParse(ageStr, out var age)) s.Age = age;
                Console.Write($"GroupId ({s.GroupId?.ToString() ?? "none"}): "); var gidStr = Console.ReadLine(); if (int.TryParse(gidStr, out var gid)) s.GroupId = gid;
                db.SaveChanges();
                Console.WriteLine("Updated");
            }
        }


        static void DeleteStudent()
        {
            Console.Write("Student Id to delete: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using (var db = new AppDbContext())
            {
                var s = db.Students.Find(id);
                if (s == null) { Console.WriteLine("Not found"); return; }
                db.Students.Remove(s);
                db.SaveChanges();
                Console.WriteLine("Deleted");
            }
        }

        // Group CRUD
        static void CreateGroup()
        {
            Console.Write("Group name: "); var name = Console.ReadLine();
            Console.Write("TeacherId (or empty): "); var tstr = Console.ReadLine(); int? tid = null; if (int.TryParse(tstr, out var ttmp)) tid = ttmp;
            using (var db = new AppDbContext())
            {
                var g = new Group { Name = name, TeacherId = tid };
                db.Groups.Add(g);
                db.SaveChanges();
                Console.WriteLine($"Group created with Id = {g.Id}");
            }
        }


        static void ListGroups()
        {
            using (var db = new AppDbContext())
            {
                var list = db.Groups.Include(g => g.Teacher).ToList();
                Console.WriteLine("\nId | Name | Teacher");
                foreach (var g in list)
                {
                    Console.WriteLine($"{g.Id} | {g.Name} | {(g.Teacher != null ? g.Teacher.FirstName + " " + g.Teacher.LastName : "(none)")}");
                }
            }
        }


        static void UpdateGroup()
        {
            Console.Write("Group Id to update: "); if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using (var db = new AppDbContext())
            {
                var g = db.Groups.Find(id);
                if (g == null) { Console.WriteLine("Not found"); return; }
                Console.Write($"Name ({g.Name}): "); var name = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(name)) g.Name = name;
                Console.Write($"TeacherId ({g.TeacherId?.ToString() ?? "none"}): "); var tstr = Console.ReadLine(); if (int.TryParse(tstr, out var tid)) g.TeacherId = tid;
                db.SaveChanges();
                Console.WriteLine("Updated");
            }
        }


        static void DeleteGroup()
        {
            Console.Write("Group Id to delete: "); if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using (var db = new AppDbContext())
            {
                var g = db.Groups.Find(id);
                if (g == null) { Console.WriteLine("Not found"); return; }
                db.Groups.Remove(g);
                db.SaveChanges();
                Console.WriteLine("Deleted");
            }
        }

        // Teacher CRUD
        static void CreateTeacher()
        {
            Console.Write("First name: "); var fn = Console.ReadLine();
            Console.Write("Last name: "); var ln = Console.ReadLine();
            Console.Write("Subject: "); var subj = Console.ReadLine();
            using (var db = new AppDbContext())
            {
                var t = new Teacher { FirstName = fn, LastName = ln, Subject = subj };
                db.Teachers.Add(t);
                db.SaveChanges();
                Console.WriteLine($"Teacher created with Id = {t.Id}");
            }
        }


        static void ListTeachers()
        {
            using (var db = new AppDbContext())
            {
                var list = db.Teachers.ToList();
                Console.WriteLine("\nId | FirstName LastName | Subject");
                foreach (var t in list)
                    Console.WriteLine($"{t.Id} | {t.FirstName} {t.LastName} | {t.Subject}");
            }
        }


        static void UpdateTeacher()
        {
            Console.Write("Teacher Id to update: "); if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using (var db = new AppDbContext())
            {
                var t = db.Teachers.Find(id);
                if (t == null) { Console.WriteLine("Not found"); return; }
                Console.Write($"First name ({t.FirstName}): "); var fn = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(fn)) t.FirstName = fn;
                Console.Write($"Last name ({t.LastName}): "); var ln = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ln)) t.LastName = ln;
                Console.Write($"Subject ({t.Subject}): "); var subj = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(subj)) t.Subject = subj;
                db.SaveChanges();
                Console.WriteLine("Updated");
            }
        }


        static void DeleteTeacher()
        {
            Console.Write("Teacher Id to delete: "); if (!int.TryParse(Console.ReadLine(), out var id)) return;
            using (var db = new AppDbContext())
            {
                var t = db.Teachers.Find(id);
                if (t == null) { Console.WriteLine("Not found"); return; }
                db.Teachers.Remove(t);
                db.SaveChanges();
                Console.WriteLine("Deleted");
            }
        }
    }
}