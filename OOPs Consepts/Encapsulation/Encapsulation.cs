using System;
using System.Collections.Generic;
using System.Text;

namespace Encapsulation
{
    public class BankAccount
    {
        private decimal balance;
        public String AccountHolder { get; private set; }

        public BankAccount(String AccountHolder, decimal balance)
        {
            this.AccountHolder = AccountHolder;
            this.balance = balance;
        }

        public decimal getBalance() => balance;

        public void Diposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}. New balance: {balance}");
            }
            else
            {
                throw new ArgumentException("Deposit amount must be positive.");
            }
        }

        public void Withdraw(decimal amount)   
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew: {amount}. New balance: {balance}");
            }
            else
            {
                throw new ArgumentException("Withdrawal amount must be positive and less than or equal to the current balance.");
            }
        }
    }

    internal class Encapsulation
    {
        public static void Main(string[] args)
        {
            BankAccount account = new BankAccount("John Doe", 5000);
            account.Diposit(1000);
            account.Withdraw(2000);
        }


    }
}
