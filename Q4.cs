using System;

public sealed class EmployeePayroll
{
    public double CalculateSalary(double basicPay, double hra, double da)
    {
        return basicPay + hra + da;
    }

    public double CalculateTax(double grossSalary)
    {
        return grossSalary * 0.10; 
    }

    public double CalculateNetSalary(double basicPay, double hra, double da)
    {
        double gross = CalculateSalary(basicPay, hra, da);
        double tax = CalculateTax(gross);
        return gross - tax;
    }
}

class Program4
{
    static void Main4()
    {
        EmployeePayroll payroll = new EmployeePayroll();
        double netSalary = payroll.CalculateNetSalary(50000, 15000, 10000);
        Console.WriteLine($"Net Salary: {netSalary:C}");
    }
}