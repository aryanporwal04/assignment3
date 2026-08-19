using System;

public class University
{
    public string UniversityName { get; set; }

    public class Department
    {
        public string DepartmentName { get; set; }
        public string HODName { get; set; }
        public int FacultyCount { get; set; }

        public void DisplayDepartmentInfo()
        {
            Console.WriteLine($"Department: {DepartmentName}");
            Console.WriteLine($"HOD: {HODName}");
            Console.WriteLine($"Faculty Members: {FacultyCount}");
        }
    }
}

class Program8
{
    static void Main8()
    {
        // Accessing the nested class requires outer class scoping syntax
        University.Department dept = new University.Department
        {
            DepartmentName = "Computer Science",
            HODName = "Dr. Chauhan",
            FacultyCount = 15
        };

        dept.DisplayDepartmentInfo();
    }
}