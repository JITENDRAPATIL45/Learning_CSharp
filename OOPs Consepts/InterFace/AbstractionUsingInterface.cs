using System;
using System.Collections.Generic;
using System.Text;

namespace InterFace
{
    //Abstraction using interface
    public interface IPayment
    {
        public void ProcessPayment(double amount);
        public void GenerateReceipt();
    }

    public class CardPayment : IPayment
    {
        private readonly string cardNumber;

        public CardPayment(string cardNumber)
        {
            this.cardNumber = cardNumber;
        }
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing card payment of {amount}, Using Card Number: {cardNumber}");
        }
        public void GenerateReceipt()
        {
            Console.WriteLine("Generating card payment receipt...");
        }
    }

    public class UPIPayment : IPayment
    {
        private readonly string upiId;
        public UPIPayment(string upiId)
        {
            this.upiId = upiId;
        }
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing UPI payment of {amount}, Using UPI ID: {upiId}");
        }
        public void GenerateReceipt()
        {
            Console.WriteLine("Generating UPI payment receipt...");
        }
    }
    
    public class NetBankingPayment : IPayment
    {
        private readonly string UserId;

        public NetBankingPayment(string UserId)
        {
            this.UserId = UserId;
        }

        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing net banking payment of {amount}, Using User ID: {UserId}");
        }

        public void GenerateReceipt()
        {
            Console.WriteLine("Generating net banking payment receipt...");
        }
    }
        

    public class PaymentService
    {
        IPayment payment;
        public PaymentService(IPayment payment)
        {
            this.payment = payment;
        }
        public void makePayment(double amount)
        {
            payment.ProcessPayment(amount);
            payment.GenerateReceipt();
        }
    }
    


    internal class AbstractionUsingInterface
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Abstraction using Interface: ");
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine();

            Console.WriteLine("Choose Payment Method: ");
            Console.WriteLine("1. Card Payment");
            Console.WriteLine("2. UPI Payment");
            Console.WriteLine("3. Net Banking Payment");
            Console.Write("Enter your choice (1-3): ");
            int choice = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter the payment amount: ");
            double amount = double.Parse(Console.ReadLine() ?? "0");

            IPayment payment;


            switch (choice)
            {
                case 1:
                    Console.Write("Enter Card Number: ");
                    string cardNumber = Console.ReadLine();
                    payment = new CardPayment(cardNumber);
                    break;

                case 2:
                    Console.Write("Enter UPI ID: ");
                    string upiId = Console.ReadLine();
                    payment = new UPIPayment(upiId);
                    break;

                case 3:
                    Console.Write("Enter User ID: ");
                    string userId = Console.ReadLine();
                    payment = new NetBankingPayment(userId);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Exiting.");
                    return;
            }
            PaymentService pay = new PaymentService(payment);
            pay.makePayment(amount);

        }

    }
}
