namespace ElectricityMeteringSystem;

public class Program
{
    static void Main(string[] args)
    {
        ElectricityAccount account = new CommercialAccount(1000, 0.15m, false, false, 100);
        account.Consume(100, false);
        account.Pay(100);
        Console.WriteLine(account.Balance);
    }
}
