using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractionUsingAbstract
{
    public abstract class Payments
    {
        abstract public void paymentProcess(decimal amount);
        abstract public void receipt();

        public static implicit operator Payments(cardPayment v)
        {
            throw new NotImplementedException();
        }
    }

    public class CardPayment1 : Payments
    {
        public string cardNumber;

        public CardPayment1 (string cardNumber)
        {
            this.cardNumber = cardNumber;
        }

        public override void paymentProcess(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} is done, With card no {cardNumber}. ");
        }

        public override void receipt()
        {
            Console.WriteLine($"Receipt is Genreated Of Card Number {cardNumber}.");
        }

    }

    public class UPIPayment1 : Payments
    {
        private string upiId;

        public UPIPayment1(string upiId)
        {
            this.upiId = upiId;
        }

        public override void paymentProcess(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} is done, With UPI Id {upiId}. ");
        }

        public override void receipt()
        {
            Console.WriteLine($"Receipt is Genreated Of UPI Id {upiId}.");
        }
    }

    public class NetBanking1 : Payments
    {
        string userId;

        public NetBanking1(string userId)
        {
            this.userId = userId;
        }
        public override void paymentProcess(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} is done, With User Id {userId}. ");
        }

        public override void receipt()
        {
            Console.WriteLine($"Receipt is Genreated Of User Id {userId}.");
        }
    }

    public class PaymentService 
    {
        Payments payment;

        public PaymentService(Payments payment)
        {
            this.payment = payment;
        }

        public void ProcessPayment(decimal amount)
        {
            payment.paymentProcess(amount);
            payment.receipt();
        }


    }


    internal class Abstraction
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Abstraction Example : ");
            Console.WriteLine("-----------------------------------------------------------------------");

            int option = 1;

            do
            {
                //Console.Write("Enter Amount : ");
                //decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
                //Console.WriteLine("-----------------------------------------------------------------------");
                //Console.WriteLine();

                //Console.Write("Select Payment option (1. Card, 2. UPI, 3. Net Banking) : ");
                //int choice = int.Parse(Console.ReadLine() ?? "0");
                //Console.WriteLine("-----------------------------------------------------------------------");
                //Console.WriteLine();

                //Payments payment;

                //switch (choice)
                //{
                //    case 1:
                //        Console.Write("Enter Card Number: ");
                //        string cardNumber = Console.ReadLine() ?? "0";
                //        payment = new CardPayment1(cardNumber);
                //        payment.paymentProcess(amount);
                //        payment.receipt();
                //        break;

                //    case 2:
                //        Console.Write("Enter UPI Id: ");
                //        string upiId = Console.ReadLine() ?? "0";
                //        payment = new UPIPayment1(upiId);
                //        payment.paymentProcess(amount);
                //        payment.receipt();
                //        break;

                //    case 3:
                //        Console.Write("Enter User Id: ");
                //        string userId = Console.ReadLine() ?? "0";
                //        payment = new NetBanking1(userId);
                //        payment.paymentProcess(amount);
                //        payment.receipt();
                //        break;

                //    default:
                //        return;

                //}

                Console.WriteLine("-----------------------------------------------------------------------");
                Console.Write("Enter One Option (1. payment, 2. exit ) : ");
                option = int.Parse(Console.ReadLine() ?? "1");
                Console.WriteLine("-----------------------------------------------------------------------");
                Console.WriteLine();

                decimal amount;
                int choice;
                Payments payment;

                switch (option)
                {
                    case 1:
                        Console.Write("Enter Amount : ");
                        amount = decimal.Parse(Console.ReadLine() ?? "0");
                        Console.WriteLine("-----------------------------------------------------------------------");
                        Console.WriteLine();

                        Console.Write("Select Payment option (1. Card, 2. UPI, 3. Net Banking) : ");
                        choice = int.Parse(Console.ReadLine() ?? "0");
                        Console.WriteLine("-----------------------------------------------------------------------");
                        Console.WriteLine();

                        

                        switch (choice)
                        {
                            case 1:
                                Console.Write("Enter Card Number: ");
                                string cardNumber = Console.ReadLine() ?? "0";
                                payment = new CardPayment1(cardNumber);
                                //payment.paymentProcess(amount);
                                //payment.receipt();
                                break;

                            case 2:
                                Console.Write("Enter UPI Id: ");
                                string upiId = Console.ReadLine() ?? "0";
                                payment = new UPIPayment1(upiId);
                                //payment.paymentProcess(amount);
                                //payment.receipt();
                                break;

                            case 3:
                                Console.Write("Enter User Id: ");
                                string userId = Console.ReadLine() ?? "0";
                                payment = new NetBanking1(userId);
                                //payment.paymentProcess(amount);
                                //payment.receipt();
                                break;

                            default:
                                return;

                        }

                        PaymentService pay = new PaymentService(payment);
                        pay.ProcessPayment(amount);
                        break;

                    case 2:
                        Console.WriteLine("Exit From Program ");
                        return;


                }

                //PaymentService payService = new PaymentService(payment);
                

            } while (option != 2);
        }
    }
}
