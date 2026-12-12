using System;
using System.Collections.Generic;
using System.Text;

namespace paymenttask.clacess
{
    public class paymen
    {


        public decimal Balance { get; protected set; }

        public paymen(decimal balance)
        {
            Balance = balance;
        }



        public virtual bool charge(decimal amount)
        {
            if (amount < 0)
            {
                return false;
            }

            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Your Balance is: {Balance}");
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient funds");
                return false;
            }
        }

        public void ProcessPayment(paymen card, decimal amount)
        {
            bool success = card.charge(amount);
        }

    }
}
