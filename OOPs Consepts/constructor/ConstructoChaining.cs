using System;
using System.Collections.Generic;
using System.Text;

namespace constructor
{

    //public class person
    //{
    //    public string name;
    //    public decimal Salary;

    //    //parameterized constructor
    //    public person()
    //    {
    //        Console.WriteLine("Default Constructor Called");
    //    }

    //    public person(string name) : this()
    //    {
    //        this.name = name;
    //        Console.WriteLine("Parameterized Constructor Called");
    //    }

    //    public person(string name, decimal Salary) : this(name)
    //    {
    //        this.Salary = Salary;
    //        Console.WriteLine("Parameterized Constructor Called");
    //    }

    //    public void Display()
    //    {
    //        Console.WriteLine("Name: " + name);
    //        Console.WriteLine("Salary: " + Salary);
    //    }

    //}

    public class person
    {
        public string name;
        public decimal Salary;

        public person()
        {
            Console.WriteLine("-------------------------------------------------------------------");
            Console.WriteLine("Parent Default Constructor Called");
            Console.WriteLine("-------------------------------------------------------------------");
        }

        public person(string name) : this()
        {
            Console.WriteLine("-------------------------------------------------------------------");
            this.name = name;
            Console.WriteLine("Parent Parameterized Constructor Called");
            Console.WriteLine("-------------------------------------------------------------------");
        }
    }

    public class person1 : person
    {
        public decimal Salary;
        public person1(string name, decimal Salary) : base(name)
        {
            Console.WriteLine("-------------------------------------------------------------------");
            this.Salary = Salary;
            Console.WriteLine("Child class Constructor Called");
            Console.WriteLine("-------------------------------------------------------------------");
        }
        public void Display()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Salary: " + Salary);
        }
    }

    internal class ConstructoChaining
    {
        static void Main(string[] args)
        {
            //person p1 = new person();
            //person p2 = new person("Jitendra");
            //person p3 = new person("Jitendra", 10000);
            //p1.Display();
            //p2.Display(); 
            //p3.Display();

            Console.WriteLine("Constructor Chaining Example : ");
            Console.WriteLine("=====================================================================");
            Console.WriteLine();

            Console.Write("Enter Employee Name : ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Enter Salary : ");
            decimal salary = decimal.Parse(Console.ReadLine() ?? "0");



            person1 p1 = new person1(name, salary);
            p1.Display();

        }
    }
}
