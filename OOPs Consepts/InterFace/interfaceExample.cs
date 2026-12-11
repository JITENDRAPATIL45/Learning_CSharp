using System;
using System.Collections.Generic;
using System.Text;

namespace InterFace
{
    public interface IPayment1 
    { 
        void ProcessPayment(decimal amount);
        void GenerateReceipt();
    }

    public class CardPayment1 : IPayment1
    {
        private readonly string cardNumber;
        public CardPayment1(string cardNumber)
        {
            this.cardNumber = cardNumber;
        }

        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing card payment of {amount}, Using Card Number: {cardNumber}");
        }
        public void GenerateReceipt()
        {
            Console.WriteLine("Generating card payment receipt...");
        }
    }

    public class UPIPayment1 : IPayment1
    {
        private readonly string upiId;
        public UPIPayment1(string upiId)
        {
            this.upiId = upiId;
        }
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing UPI payment of {amount}, Using UPI ID: {upiId}");
        }
        public void GenerateReceipt()
        {
            Console.WriteLine("Generating UPI payment receipt...");
        }
    }

    public class NetBankingPayment1 : IPayment1
    {
        private readonly string UserId;
        public NetBankingPayment1(string UserId)
        {
            this.UserId = UserId;
        }
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing net banking payment of {amount}, Using User ID: {UserId}");
        }
        public void GenerateReceipt()
        {
            Console.WriteLine("Generating net banking payment receipt...");
        }
    }

    public class PaymentSrivice
    {
        IPayment1 payment ;
        public PaymentSrivice (IPayment1 payment)
        {
            this.payment = payment;
        }
        public void MakePayment(decimal amount)
        {
            Console.WriteLine("-----------------------------------------------------------------------------------");
            payment.ProcessPayment(amount);
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine("Payment processed successfully.");
            Console.WriteLine("-----------------------------------------------------------------------------------");
            payment.GenerateReceipt();
            Console.WriteLine("-----------------------------------------------------------------------------------");
        }

    }

    internal class InterfaceExample
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine("Select Payment Method:");
            Console.WriteLine("1. Card Payment");
            Console.WriteLine("2. UPI Payment");
            Console.WriteLine("3. Net Banking Payment");
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.Write("Enter your choice (1-3): ");
            int choice = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("-----------------------------------------------------------------------------------");

            Console.Write("Enter the amount to be paid: ");
            decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine();

            IPayment1 payment;

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Card Number: ");
                    string cardNumber = Console.ReadLine() ?? "0";
                    payment = new CardPayment1(cardNumber);
                    break;

                case 2:
                    Console.Write("Enter UPI ID: ");
                    string upiId = Console.ReadLine() ?? "0";
                    payment = new UPIPayment1(upiId);
                    break;

                case 3:
                    Console.Write("Enter User ID: ");
                    string userId = Console.ReadLine() ?? "0";
                    payment = new NetBankingPayment1(userId);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Exiting...");
                    return;
            }

            PaymentSrivice paymentService = new PaymentSrivice(payment);
            paymentService.MakePayment(amount);

        }

    }
}
