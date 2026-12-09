using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractionUsingAbstract
{

    public abstract class Payment
    {
        abstract public void ProcessPayment(decimal amount);
        abstract public void Receipt();

    }

    public class cardPayment : Payment
    {
        private readonly string cardNumber;
        public cardPayment(string cardNumber)
        {
            this.cardNumber = cardNumber;
        }


        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Payment is done of {amount}, with card {cardNumber}");
        }
        public override void Receipt()
        {
            Console.WriteLine($"Card payment receipt generated for card {cardNumber}");
        }
    }

    public class UPIPayment : Payment
    {
        private readonly string UPIId;
        public UPIPayment(string UPIId)
        {
            this.UPIId = UPIId;
        }


        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Payment is done of {amount}, with UPI ID {UPIId}");
        }
        public override void Receipt()
        {
            Console.WriteLine($"UPI payment receipt generated for UPI ID {UPIId}");
        }
    }

    public class NetBanking : Payment
    {
        private readonly string UserID;
        public NetBanking(string UserID)
        {
            this.UserID = UserID;
        }


        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Payment is done of {amount}, with User ID {UserID}");
        }
        public override void Receipt()
        {
            Console.WriteLine($"Net Banking payment receipt generated for User ID {UserID}");
        }
    }

    public class paymentService
    {
        private Payment _payment;
        public paymentService(Payment _payment)
        {
            this._payment = _payment;
        }

        public void MakePayment(decimal amount)
        {
            _payment.ProcessPayment(amount);
            _payment.Receipt();
        }
    }

    internal class AbstractionUsingAbstract
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Abstraction using Abstract class");
            Console.WriteLine("================================");
            Console.WriteLine();


            Console.Write("Select Payment Method (1-Card, 2-UPI, 3-Net Banking):");
            int choice = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter Payment Amount:");
            decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
            Payment payment;



            switch (choice)
            {
                case 1:
                    Console.Write("Enter Card Number:");
                    string cardNumber = Console.ReadLine();
                    payment = new cardPayment(cardNumber);
                    break;

                case 2:
                    Console.Write("Enter UPI ID:");
                    string UPIId = Console.ReadLine();
                    payment = new UPIPayment(UPIId);
                    break;

                case 3:
                    Console.Write("Enter User ID:");
                    string UserID = Console.ReadLine();
                    payment = new NetBanking(UserID);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Exiting.");
                    return;
            }

            paymentService p = new paymentService(payment);
            p.MakePayment(amount);

        }
    }
}
