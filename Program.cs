public class Account
{
    public string Name { get; }
    private double balance;
    public double Balance
    {
        get { return balance; }
    }
    public Account(string name, double initialBalance)
    {
        Name = name;
        if (initialBalance >= 0)
            balance = initialBalance;
        else
            balance = 0;
    }
    public void Deposit(double amount)
    {
        if (amount > 0)
            balance += amount;
    }
    public void Withdraw(double amount)
    {
        if (amount > 0 && balance - amount >= 0)
            balance -= amount;
    }
}
class Program
{
    static void Main()
    {
        Account heikkisAccount = new Account("Heikki's account", 100.00);
        Account heikkisSwissAccount = new Account("Heikki's account in Switzerland", 1000000.00);

        heikkisAccount.Withdraw(20);
        Console.WriteLine("The balance of Heikki's account is: " + heikkisAccount.Balance);

        heikkisSwissAccount.Deposit(200);
        Console.WriteLine("The balance of Heikki's other account is: " + heikkisSwissAccount.Balance);
    }
}