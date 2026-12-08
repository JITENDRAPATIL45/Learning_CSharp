using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

//base class
public class Account
{

    public String AccountHolder { get; set; }
    public decimal Balance { get; set; }
    public void Deposit(decimal amount)
    {
        Balance += amount;
        Console.WriteLine($"Deposited {amount}. New balance: {Balance}");
    }

    public decimal OverdraftLimit { get; set; }
    public void Withdraw(decimal amount)
    {
        if (Balance + OverdraftLimit >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrew {amount}. New balance: {Balance}");
        }
        else
        {
            Console.WriteLine($"Withdrawal of {amount} exceeds overdraft limit. Current balance: {Balance}, Overdraft limit: {OverdraftLimit}");
        }
    }

    public void CheckBalance()
    {
        Console.WriteLine($"Your Balance is : {Balance}" );
    }
}

//Single Inheritance: 

//Derived class
public class SavingsAccount : Account
{
    public decimal InterestRate { get; set; }
    public void ApplyInterest()
    {
        decimal interest = Balance * InterestRate / 100;
        Balance += interest;
        //Console.WriteLine($"Applied interest: {interest}. New balance: {Balance}");
    }
}


//multilevel inheritance:

//Derived from Derived Class
public class PremiumSaving : SavingsAccount
{
    public decimal BonusInterestRate { get; set; }
    public void ApplyBonusInterest()
    {
        decimal bonusInterest = Balance * BonusInterestRate / 100;
        Balance += bonusInterest;
        Console.WriteLine($"Applied bonus interest: {bonusInterest}. New balance: {Balance}");
    }
}


//hirarchical inheritance:

//Derived from Class who is Bace Class for Multiple Classes 
public class CurentAccount : Account
{
    public decimal OverdraftLimit { get; set; }
    public void Withdraw(decimal amount)
    {
        if (Balance + OverdraftLimit <= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrew {amount}. New balance: {Balance}");
        }
        else
        {
            Console.WriteLine($"Withdrawal of {amount} exceeds overdraft limit. Current balance: {Balance}, Overdraft limit: {OverdraftLimit}");
        }
    }
}


namespace Inheritance
{
    internal class Inheritance
    {
        static void Main(string[] args)
        {
            //single inheritance example:
            Console.WriteLine("Single inheritance example:");
            SavingsAccount SA = new SavingsAccount();
            //Console.Write("Enter Account Holder Name: ");
            SA.AccountHolder = "Jitendra Patil";
            SA.Balance = 1000;
            SA.InterestRate = 5;
            SA.ApplyInterest();
            int option;
            do
            {
                Console.WriteLine($"Welcome {SA.AccountHolder}, Select Following Options :");
                Console.WriteLine("1. Deposit \n2. Withdraw \n3. Balance Check \n4. Exit");
                Console.Write("Enter Option: ");
                option = Convert.ToInt32(Console.ReadLine());
                switch (option)
                {
                    case 1 :
                        Console.Write("Enter Amount : ");
                        decimal De_amount = Convert.ToDecimal(Console.ReadLine());
                        SA.Deposit(De_amount);
                        SA.ApplyInterest();

                        break;

                    case 2 :
                        Console.Write("Enter Amount : ");
                        decimal Wi_amount = Convert.ToDecimal(Console.ReadLine());
                        SA.Withdraw(Wi_amount);

                        break;

                    case 3 :
                        SA.CheckBalance();
                        break;

                    case 4:
                        Console.WriteLine("Thanks for visit ");

                        break;

                    default :
                        Console.WriteLine("Please select Right Option (1, 2, 3, 4)");

                        break;
                }
            } while (option != 4);
            

            
            Console.WriteLine();


            //multilevel inheritance example:
            //Console.WriteLine("Multilevel inheritance example:");
            //PremiumSaving PS = new PremiumSaving();
            //PS.AccountHolder = "Jitendra patil";
            //PS.Balance = 1000;
            //PS.InterestRate = 5;
            //PS.BonusInterestRate = 2;
            //Console.WriteLine($"Account Holder: {PS.AccountHolder}, Balance: {PS.Balance}, Interest Rate: {PS.InterestRate}%, Bonus Interest Rate: {PS.BonusInterestRate}%");
            //PS.Deposit(1000);
            //PS.ApplyInterest();
            //Console.WriteLine($"Balance after applying interest: {PS.Balance}");
            //PS.ApplyBonusInterest();
            //Console.WriteLine($"Balance after applying bonus interest: {PS.Balance}");
            //Console.WriteLine();


            //hierarchical inheritance example:
            //Console.WriteLine("Hierarchical inheritance example:");
            //CurentAccount CA = new CurentAccount();
            //CA.AccountHolder = "Jitendra patil";
            //CA.Balance = 500;
            //CA.OverdraftLimit = -1000;
            //CA.Withdraw(100);
            //Console.WriteLine();
    
       
        }
    }
}


