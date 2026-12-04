
// Contract, Agreement
using System;

interface IPaymentGateWay {

    public void Pay(decimal AmountToBePaid); 


}
interface IGreeting
{
    public void Greet();
}

class JazzCash : IPaymentGateWay, IGreeting
{
    public void Greet()
    {
        Console.WriteLine("Hello User ThankYou for choosing JazzCash");
    }
    public void Pay(decimal AmountToBePaid)
    {
        Console.WriteLine($"User will pay the amount {AmountToBePaid} through JazzCash !!");
    }
}

class EasyPaisa : IPaymentGateWay, IGreeting
{
    public void Greet()
    {
        Console.WriteLine("Hello User ThankYou for choosing EasyPaisa");
    }
    public void Pay(decimal AmountToBePaid)
    {
        Console.WriteLine($"User will pay the amount {AmountToBePaid} through EasyPaisa !!");
    }
}

class Program
{
    static void Main()
    {
        EasyPaisa myobj = new EasyPaisa();
        myobj.Greet();
        myobj.Pay(2000);
    }
}
