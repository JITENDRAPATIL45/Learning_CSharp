using System;
using System.Collections.Generic;
using System.Text;

namespace CompileTimePolymorphism
{
    class overloading
    {
        //Method Overloading
        public double CalculateTax(double areaInSqft) 
        { 
            return areaInSqft * 10;
        }

        public double CalculateTax(decimal propertyValue)
        {
            return (double)propertyValue * 0.02;    
        }

        public double CalculateTax(double areaInSqft, double ratePerSqft)
        {
            return areaInSqft * ratePerSqft;
        }

        public double CalculateTax(decimal propertyValue, double serviceCharge)
        {
            return (double)(propertyValue * 0.015m) + serviceCharge;
        }

    }

    internal class CompileTimePolymorphism
    {
        public static void Main(string[] args)
        {
            //overloading obj = new overloading();
            //obj.Add(5, 10);
            //Console.WriteLine();
            //obj.Add(5.5, 10.5);


            overloading tax = new overloading();
            Console.WriteLine("Tax (by area) : " + tax.CalculateTax(1500.0));
            Console.WriteLine("Tax (by property value) : " + tax.CalculateTax(5000000.0m));
            Console.WriteLine("Tax (by area and rate) : " + tax.CalculateTax(2000.0, 12.5));
            Console.WriteLine("Tax (by property value and service charge) : " + tax.CalculateTax(500000.0m, 100.0));
        }
    }
}
