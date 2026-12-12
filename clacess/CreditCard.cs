using System;
using System.Collections.Generic;
using System.Text;

namespace paymenttask.clacess
{
    internal class CreditCard : paymen
    {

        public decimal CreditLimit { get; private set; }



        public CreditCard(decimal balance, decimal creditLimit) : base(balance)
        {
            CreditLimit = creditLimit;
            
        }
        public override bool charge(decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            if (Balance - amount < - CreditLimit)
            {

                Console.WriteLine("Insufficient credit limit");
                return false;
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"Your Balance is: {Balance}");
                return true;
            }
        }
    }
}
