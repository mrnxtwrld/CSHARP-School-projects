using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_App_2025
{
    //Bank account to handke deposits & withdrawals
    class BankAccount
    {
        //balance field
        public double Balance { get; private set; } //read-only balance property

        //add in a constru(ctor to initialize account with the initial balance
        public BankAccount(double initialBalance)
        {
            Balance = initialBalance;

        }
        //deposit method to add money to the account
        public void Deposit(double amount)
        {
            Balance += amount;
        }

        //withdrawal method with validation ( prevents overdrafts)
        public bool Withdraw(double amount)
        {
            if (amount > Balance)
                return false; //transaction fails due to insufficient funds

            Balance -= amount;
            return true; //transaction successful
        }
    }
}
