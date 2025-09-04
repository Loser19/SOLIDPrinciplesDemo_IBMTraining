using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDPrinciplesDemo
{
    public class LSP
    {
        public static void Liskov_Substitution_Principle() // Subtypes must be substitutable for their base types
        {
            double amount;
            Console.Write("Enter the amount: ");
            amount = Convert.ToDouble(Console.ReadLine());
            BankAccount savings = new SavingsAccount(amount);
            BankAccount current = new CurrentAccount(amount);

            double withdrawAmountSaving;
            double withdrawAmountCurrent;
            Console.Write("Enter amount to withdraw from Savings Account: ");
            withdrawAmountSaving = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter amount to withdraw from Current Account: ");
            withdrawAmountCurrent = Convert.ToDouble(Console.ReadLine());
            savings.Withdraw(withdrawAmountSaving);
            current.Withdraw(withdrawAmountCurrent);
        }
    }

    public abstract class BankAccount
    {
        public double Balance { get; set; }
        public BankAccount(double balance) => Balance = balance;

        public abstract void Withdraw(double amount);
    }

    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(double balance) : base(balance) { }

        public override void Withdraw(double amount)
        {
            if (Balance - amount >= 1000) // Minimum balance rule
            {
                Balance -= amount;
                Console.WriteLine($"Savings Account: Withdraw {amount}, Balance={Balance}");
            }
            else
            {
                Console.WriteLine("Cannot withdraw: Minimum balance 1000 required.");
            }
        }
    }

    public class CurrentAccount : BankAccount
    {
        public CurrentAccount(double balance) : base(balance) { }

        public override void Withdraw(double amount)
        {
            Balance -= amount;
            Console.WriteLine($"Current Account: Withdraw {amount}, Balance={Balance}");
        }
    }
}
