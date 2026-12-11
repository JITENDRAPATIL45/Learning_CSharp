using System;
using System.Collections.Generic;
using System.Text;

namespace Encapsulation
{
    public class Account
    {
        private int accountNumber { get; set; }
        private string accountHolder {  get; set; }
        public decimal balance { get; private set; }

        public Account (int accountNumber, string accountHolder, decimal balance){
            this.accountNumber = accountNumber;
            this.accountHolder = accountHolder;
            this.balance = balance;
        }

    }

    internal class EncapsulationExample
    {
        public static void Main(string[] args)
        {

        }

    }
}
