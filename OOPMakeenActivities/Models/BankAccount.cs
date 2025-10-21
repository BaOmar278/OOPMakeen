using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models
{
    internal class BankAccount
    {
        static int totalAccounts;
        public int accountaNumber { get; set; }
        public string owner { get; set; }
        public decimal balance { get; set; }

        public BankAccount(int accountaNumber, string owner, decimal balance)
        {
            this.accountaNumber = accountaNumber;
            this.owner = owner;
            this.balance = balance;
            totalAccounts++;
        }
        public void Deposit(decimal amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Deposit amount must be positive");

            }
            else
            {
                balance += amount;
                Console.WriteLine($"Deposited {amount}. New balance is {balance}");
            }
        }
        public void Withdraw(decimal amount)
        {
            if (amount < 0)
            {
                Console.WriteLine("Withdraw amount must be positive");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient funds");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount}. New balance is {balance}");
            }
        }
        public static int GetTotalAccounts()
        {
            return totalAccounts;

        }
    }
}
