using System;

class CreditCard
{
    public string CardNumber { get; set; }
    public string Owner { get; set; }
    public string ExpiryDate { get; set; }
    public int Pin { get; private set; }
    public double CreditLimit { get; set; }
    public double Balance { get; private set; }
    public double Target { get; set; }

    public event Action<string> MoneyAdded;
    public event Action<string> MoneySpent;
    public event Action<string> CreditStarted;
    public event Action<string> TargetReached;
    public event Action<string> PinChanged;

    public CreditCard(string number, string owner, string date,
                      int pin, double limit, double balance, double target)
    {
        CardNumber = number;
        Owner = owner;
        ExpiryDate = date;
        Pin = pin;
        CreditLimit = limit;
        Balance = balance;
        Target = target;
    }

    public void AddMoney(double amount)
    {
        if (amount <= 0)
        {
            return;
        }

        double oldBalance = Balance;
        Balance += amount;

        if (MoneyAdded != null)
        {
            MoneyAdded("Added: " + amount);
        }

        if (oldBalance < Target && Balance >= Target && TargetReached != null)
        {
            TargetReached("Target: " + Target);
        }
    }

    public void SpendMoney(double amount)
    {
        if (amount <= 0 || amount > Balance + CreditLimit)
        {
            Console.WriteLine("Not enough money");
            return;
        }

        bool usedOwnMoney = Balance >= 0;
        Balance -= amount;

        if (MoneySpent != null)
        {
            MoneySpent("Spent: " + amount);
        }

        if (usedOwnMoney && Balance < 0 && CreditStarted != null)
        {
            CreditStarted("Credit started");
        }
    }

    public void ChangePin(int oldPin, int newPin)
    {
        if (oldPin != Pin)
        {
            Console.WriteLine("Wrong PIN");
            return;
        }

        Pin = newPin;

        if (PinChanged != null)
        {
            PinChanged("PIN changed");
        }
    }

    public void Show()
    {
        Console.WriteLine("Card: " + CardNumber);
        Console.WriteLine("Owner: " + Owner);
        Console.WriteLine("Date: " + ExpiryDate);
        Console.WriteLine("Limit: " + CreditLimit);
        Console.WriteLine("Balance: " + Balance);
    }
}

class Program
{
    static void Main()
    {
        CreditCard card = new CreditCard(
            "1111 2222 3333 4444", "Ivan Ivanov", "12/30",
            1234, 1000, 500, 1000
        );

        card.MoneyAdded += message => Console.WriteLine(message);
        card.MoneySpent += message => Console.WriteLine(message);
        card.CreditStarted += message => Console.WriteLine(message);
        card.TargetReached += message => Console.WriteLine(message);
        card.PinChanged += message => Console.WriteLine(message);

        card.Show();
        Console.WriteLine();

        card.AddMoney(600);
        card.SpendMoney(1200);
        card.ChangePin(1234, 4321);

        Console.WriteLine();
        card.Show();
    }
}
