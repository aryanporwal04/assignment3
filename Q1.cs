using System;

public static class StudentUtility
{
    public static double CalculatePercentage(double totalMarks, double maxMarks)
    {
        if (maxMarks <= 0) return 0;
        return (totalMarks / maxMarks) * 100;
    }

    public static char CalculateGrade(double percentage)
    {
        if (percentage >= 90) return 'A';
        if (percentage >= 75) return 'B';
        if (percentage >= 60) return 'C';
        if (percentage >= 50) return 'D';
        return 'F';
    }

    public static double CalculateAttendancePercentage(int attendedClasses, int totalClasses)
    {
        if (totalClasses <= 0) return 0;
        return ((double)attendedClasses / totalClasses) * 100;
    }
}

class Program1
{
    static void Main()
    {
        double percentage = StudentUtility.CalculatePercentage(435, 500);
        char grade = StudentUtility.CalculateGrade(percentage);
        double attendance = StudentUtility.CalculateAttendancePercentage(42, 50);

        Console.WriteLine($"Percentage: {percentage:F2}%");
        Console.WriteLine($"Grade: {grade}");
        Console.WriteLine($"Attendance: {attendance:F2}%");
    }
}