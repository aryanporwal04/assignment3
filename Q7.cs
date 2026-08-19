//using System;
//using System.Collections.Generic;

//public class Repository<T>
//{
//    private List<T> items = new List<T>();

//    public void Add(T item)
//    {
//        items.Add(item);
//    }

//    public List<T> GetAll()
//    {
//        return items;
//    }
//}

//public class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//}

//class Program7
//{
//    static void Main7()
//    {
//        // Repository for Student (from Q6 record)
//        Repository<Student> studentRepo = new Repository<Student>();
//        studentRepo.Add(new Student(1, "John", "MCA", 3));

//        // Repository for Employee
//        Repository<Employee> empRepo = new Repository<Employee>();
//        empRepo.Add(new Employee { Id = 501, Name = "Sarah" });

//        Console.WriteLine("Students in Repository:");
//        foreach (var s in studentRepo.GetAll())
//        {
//            Console.WriteLine(s);
//        }

//        Console.WriteLine("\nEmployees in Repository:");
//        foreach (var e in empRepo.GetAll())
//        {
//            Console.WriteLine($"ID: {e.Id}, Name: {e.Name}");
//        }
//    }
//}