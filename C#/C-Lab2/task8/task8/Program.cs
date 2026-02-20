using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace task8
{
    interface IPrintable
    {
        void PrintDetails();
        
    }
    interface ITransactable
    {
        void Withdraw(double amount);
        void Deposit(double amount);

    }
    abstract class Account:IPrintable, ITransactable
    {
        private static int counter = 1000;

        public int AccountNumber { get; }
        public double Balance { get; protected set; }
        public string OwnerName { get; set; }
        protected Account(string ownerName, double Balance)
        {
            AccountNumber = ++counter;
            OwnerName = ownerName;
            this.Balance = Balance;
        }
        public abstract double CalculateInterest();
        public void PrintDetails()
        {
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Owner: {OwnerName}");
            Console.WriteLine($"Balance: {Balance}");
        }
        public virtual void Deposit(double amount) { }
        public virtual void Withdraw(double amount) { }

    }
    class SavingsAccount : Account
    {
        private double interestRate;

        public SavingsAccount(string owner, double balance, double rate)
            : base(owner, balance)
        {
            interestRate = rate;
        }

        public override double CalculateInterest()
        {
            return Balance * interestRate / 100;
        }

        public void ApplyInterest()
        {
            Balance += CalculateInterest();
        }
    }
    class CheckingAccount : Account
    {
        private double overdraftLimit;

        public CheckingAccount(string owner, double balance, double overdraft)
            : base(owner, balance)
        {
            overdraftLimit = overdraft;
        }

        public override double CalculateInterest()
        {
            return 0; 
        }

        public override void Withdraw(double amount)
        {
            if (amount > 0 && Balance - amount >= -overdraftLimit)
                Balance -= amount;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Account[] accounts = new Account[2];

            accounts[0] = new SavingsAccount("Ahmed", 1000, 5);
            accounts[1] = new CheckingAccount("Sara", 2000, 500);

            accounts[0].Deposit(500);
            ((SavingsAccount)accounts[0]).ApplyInterest();

            accounts[1].Withdraw(2200);

            foreach (Account acc in accounts)
            {
                acc.PrintDetails();
                Console.WriteLine("Interest: " + acc.CalculateInterest());
                Console.WriteLine("----------------------");
            }

            Console.ReadLine();
        }

    }
}
