using System;
using System.Collections.Generic;
using System.Text;

using MyApp;

namespace MyApp
{
    class ConstructorExample
    {

        public int id;
        public string name;
        public int age;

        //constructor

        //parameterized constructor
        public ConstructorExample(int id, string name, int age)
        {
            this.id = id;
            this.name = name;
            this.age = age;
            Console.WriteLine("Inside Parameterized Constructor, object initialized.");
        }

        //copy constructor
        public ConstructorExample(ConstructorExample p)
        {
            id = p.id;
            name = p.name;
            age = p.age;
            Console.WriteLine("Copy Constructor Created : ");
        }


        public void Display()
        {
            Console.WriteLine("Id: " + id);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        //parameterized constructor
        Console.WriteLine("Parameterized Constructor Example: ");
        Console.WriteLine();
        ConstructorExample p = new ConstructorExample(101, "Jitendra", 21);
        Console.WriteLine("Details of the person:");
        p.Display();

        Console.WriteLine();
        Console.WriteLine("--------------------------------------------");
        Console.WriteLine();

        //copy constructor
        Console.WriteLine("Copy Constructor Example: ");
        Console.WriteLine();
        ConstructorExample p1 = new ConstructorExample(p);
        Console.WriteLine("Details of the copied person:");
        p1.Display();

        Console.WriteLine();
        Console.WriteLine("--------------------------------------------");
        Console.WriteLine();

        p1.name = "Rohit";
        Console.WriteLine("Details of the modified copied person:");
        p1.Display();


    }
}