using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace Bankaccount
{
    internal class Program
    {
        class BankAccount
        {
            int accountNumber;
            string CustomerName;
            double balance;
            static string bankName;
            static string bankAddress;
            static long bankmobileNumber;
            static BankAccount()
            {
                bankName = "MyBank";
                bankAddress = "123 Main St, Village,Country";
                bankmobileNumber = 1234567890;
            }
            public BankAccount(string name, int accNo)
            {
                accountNumber = accNo;
                CustomerName = name;
            }
            public void CreateAccount(double initialAmount)
            {
                balance = balance + initialAmount;
                Console.WriteLine("Account created successfully");
                Console.WriteLine("AccountNumber: " + accountNumber);
                Console.WriteLine("CustomerName: " + CustomerName);
                Console.WriteLine("Initial Balance: " + balance);  
            }
            internal void Deposit(double amount)
            {
                balance = balance + amount;
                Console.WriteLine("Depositing Amount: " + amount);
                Console.WriteLine("Amount deposited successfully. New Balance: " + balance);
            }
            internal void Withdraw(double amount)
            {
                if (amount > balance)
                {
                    Console.WriteLine("Insufficient balance. Withdrawal failed.");
                }
                else
                {
                    balance = balance - amount;
                    Console.WriteLine("withdrawing Amount: " + amount);
                    Console.WriteLine("Amount withdrawn successfully. New Balance: " + balance);
                }
            }
            internal static void DisplayAccountInfo()
            {
                Console.WriteLine("Bank Name: " + bankName);
                Console.WriteLine("Bank Address: " + bankAddress);
                Console.WriteLine("Bank Mobile Number: " + bankmobileNumber);
            }
        }

        static void Main(string[] args)
        {
            BankAccount bank = new BankAccount("ram", 1001);
            bank.CreateAccount(5000);
            bank.Deposit(2000);
            bank.Withdraw(1500);
            BankAccount.DisplayAccountInfo();
            Console.ReadLine();
        }
    }
}
