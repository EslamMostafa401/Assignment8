using paymenttask.clacess;
namespace paymenttask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            paymen paymen = new paymen(1000);

            paymen.charge(500);
            Console.WriteLine("================");
            CreditCard creditCard = new CreditCard(1000, 500);
            creditCard.charge(1400);
            Console.WriteLine("================");

            DebitCard debitCard = new DebitCard(1000);
            debitCard.charge(500);
            Console.WriteLine("================");

            paymen.ProcessPayment(creditCard, 100);
            paymen.ProcessPayment(debitCard, 200);

        }
    }
}
