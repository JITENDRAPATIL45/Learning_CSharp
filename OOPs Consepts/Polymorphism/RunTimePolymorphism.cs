using System;
using System.Collections.Generic;
using System.Text;

namespace RunTimePolymorphisms
{
    class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }

        public virtual double CalculateSalary()
        {
            return BaseSalary;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }

    class FullTimeEmployee : Employee
    {
        public double Bonus { get; set; }
        public override double CalculateSalary()
        {
            return BaseSalary + Bonus;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }

    class PartTimeEmployee : Employee
    {
        public double HourlyRate { get; set; }
        public int HoursWorked { get; set; }
        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }

    class TemporaryEmployee : Employee
    {
        public double DailyRate { get; set; }
        public int DaysWorked { get; set; }
        public override double CalculateSalary()
        {
            return DailyRate * DaysWorked;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Salary: {CalculateSalary()}");
        }
    }

    internal class RunTimePolymorphism
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Run Time Polymorphism Example: ");
            Console.WriteLine();

            // Full Time Employee
            Employee e1 = new FullTimeEmployee() { Name = "Jitendra", BaseSalary = 50000, Bonus = 5000 };


            Employee e2 = new PartTimeEmployee() { Name = "Kundan", BaseSalary = 30000, HourlyRate = 25, HoursWorked = 40 };

            Employee e3 = new TemporaryEmployee() { Name = "Hitesh", BaseSalary = 25000, DailyRate = 100, DaysWorked = 20 };

            Console.WriteLine("Employee Details:");

            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("Full Time Employee:");
            e1.DisplayInfo();

            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("Part Time Employee:");
            e2.DisplayInfo();

            Console.WriteLine("-------------------------------------------");

            Console.WriteLine("Temporary Employee:");
            e3.DisplayInfo();
        }
    }
}
