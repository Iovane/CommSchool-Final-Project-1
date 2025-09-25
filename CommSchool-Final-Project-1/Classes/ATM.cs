using Serilog;

namespace CommSchool_Final.Classes;

public class Atm(User currentUser)
{
    private readonly Dictionary<(Currency, Currency), double> _exchangeRates = new()
    {
        { (Currency.GEL, Currency.USD), 1 / 2.7 },
        { (Currency.GEL, Currency.EUR), 1 / 3.0 },
        { (Currency.USD, Currency.GEL), 2.7 },
        { (Currency.USD, Currency.EUR), 0.9 },
        { (Currency.EUR, Currency.GEL), 3.0 },
        { (Currency.EUR, Currency.USD), 1.1 },
    };
    
    public bool ShowMenu()
    {
        Console.WriteLine("""
                          Choose an option:
                          1. View Balance
                          2. Withdraw
                          3. Deposit
                          4. View last 5 transactions
                          5. Change PIN
                          6. Currency conversion
                          7. Exit
                          """);


        var choice = Console.ReadLine()!;
        switch (choice)
        {
            case "1":
                ShowBalance();
                break;
            case "2":
                Withdraw();
                break;
            case "3":
                Deposit();
                break;
            case "4":
                ShowRecentTransactions();
                break;
            case "5":
                ChangePin();
                break;
            case "6":
                ConvertCurrency();
                break;
            case "7":
                FileWriter.SaveUserData(currentUser);
                return false;
            default:
                Console.WriteLine("Invalid menu choice \n");
                Log.Warning("Invalid menu choice");
                break;
        }

        return true;
    }

    public bool ValidateCard()
    {
        Console.Write("Enter card number: ");
        var cardNum = Console.ReadLine()?.Trim();

        Console.Write("Enter expiration date (MM/YY): ");
        var expDate = Console.ReadLine()?.Trim();

        Console.Write("Enter CVC: ");
        var cvc = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(cardNum) || string.IsNullOrEmpty(expDate) || string.IsNullOrEmpty(cvc))
        {
            Console.WriteLine("Card details cannot be empty. \n");
            Log.Warning("Empty card details provided");
            return false;
        }

        if (!Helper.IsValidCreditCard(cardNum))
        {
            Console.WriteLine("Invalid card number format. \n");
            Log.Warning("Invalid card number format");
            return false;
        }

        if (!Helper.IsValidExpiryDate(expDate))
        {
            Console.WriteLine("Invalid expiry date format. \n");
            Log.Warning("Invalid expiry date format");
            return false;
        }

        if (!int.TryParse(cvc, out var cvcNumber))
        {
            Console.WriteLine("Invalid CVC format. \n");
            Log.Warning("Invalid CVC format");
            return false;
        }

        if (cardNum != currentUser.cardDetails.cardNumber ||
            expDate != currentUser.cardDetails.expirationDate ||
            cvcNumber != currentUser.cardDetails.cvc)
        {
            Console.WriteLine("Card details do not match. \n");
            Log.Warning("Mismatched card details");
            return false;
        }

        Log.Information("Card validated successfully");
        return true;
    }

    public bool ValidatePin()
    {
        Console.Write("Enter PIN: ");
        var pin = Console.ReadLine();

        if (pin != null && pin == currentUser.GetPin())
        {
            Log.Information("PIN validated successfully");
            return true;
        }

        Console.WriteLine("Invalid PIN. \n");
        Log.Warning("Invalid PIN attempt");

        return false;
    }

    private void ShowBalance()
    {
        var balanceGel = currentUser.GetBalanceGEL();
        var balanceUsd = currentUser.GetBalanceUSD();
        var balanceEur = currentUser.GetBalanceEUR();

        Console.WriteLine($"Your balance is: {balanceGel} GEL, {balanceUsd} USD, {balanceEur} EUR");
        Log.Information("Balances displayed: {balanceGel} GEL, {balanceUsd} USD, {balanceEur} EUR",
            balanceGel, balanceUsd, balanceEur);
        
        AddTransaction(TransactionType.CheckBalance, balanceGel, balanceUsd, balanceEur);
    }

    private void Withdraw()
    {
        Console.WriteLine("""
                          Choose currency to withdraw:
                          1 -> GEL
                          2 -> USD
                          3 -> EUR
                          """);

        if (!Enum.TryParse(Console.ReadLine()?.Trim(), out Currency currency))
        {
            Console.WriteLine("Invalid currency choice \n");
            Log.Information("Invalid currency choice provided");
            return;
        }

        Console.Write("Enter amount to withdraw: ");

        if (!double.TryParse(Console.ReadLine()?.Trim(), out var amount))
        {
            Console.WriteLine("Invalid amount \n");
            Log.Information("Invalid amount provided");
            return;
        }

        var balance = GetBalance(currency);

        if (amount > balance)
        {
            Console.WriteLine("Insufficient funds \n");
            Log.Warning("Withdraw failed: insufficient funds");
            return;
        }

        SetBalance(currency, balance - amount);

        AddTransaction(TransactionType.Withdraw,
            currency == Currency.GEL ? -amount : 0,
            currency == Currency.USD ? -amount : 0,
            currency == Currency.EUR ? -amount : 0);

        Console.WriteLine($"You withdrew {amount} {currency} \n");
        Log.Information("Withdraw successful: {Amount} {Currency}", amount, currency);
    }

    private void Deposit()
    {
        Console.WriteLine("""
                          Choose currency to deposit:
                          1 -> GEL
                          2 -> USD
                          3 -> EUR
                          """);

        if (!Enum.TryParse(Console.ReadLine()?.Trim(), out Currency currency))
        {
            Console.WriteLine("Invalid currency choice \n");
            Log.Information("Invalid currency choice provided");
            return;
        }

        Console.Write("Enter amount to deposit: ");

        if (!double.TryParse(Console.ReadLine()?.Trim(), out var amount) || amount <= 0)
        {
            Console.WriteLine("Invalid amount \n");
            Log.Information("Invalid amount provided");
            return;
        }

        var balance = GetBalance(currency);

        SetBalance(currency, balance + amount);

        AddTransaction(TransactionType.Deposit,
            currency == Currency.GEL ? amount : 0,
            currency == Currency.USD ? amount : 0,
            currency == Currency.EUR ? amount : 0);

        Console.WriteLine($"You deposited {amount} {currency} \n");
        Log.Information("Deposit successful: {Amount} {Currency}", amount, currency);
    }


    private void ShowRecentTransactions()
    {
        var recentTransactions = currentUser.transactionHistory.TakeLast(5);
        recentTransactions.ToList().ForEach(t => Console.WriteLine(t + "\n"));

        Log.Information("Recent transactions successful {recentTransactions}", recentTransactions);
        AddTransaction(TransactionType.GetRecentTransactions);
    }

    private void ChangePin()
    {
        Console.Write("Enter new PIN: ");
        var newPin = Console.ReadLine()!;

        if (string.IsNullOrEmpty(newPin))
        {
            Console.WriteLine("PIN cannot be empty");
            Log.Warning("Empty PIN provided");
            
            return;
        }
        
        if (newPin.Length != 4)
        {
            Console.WriteLine("PIN must be 4 digits long");
            Log.Warning("Invalid PIN length");
            
            return;
        }

        currentUser.SetPin(newPin);
        Console.WriteLine("PIN changed successfully");
        Log.Information("PIN changed successfully");

        AddTransaction(TransactionType.ChangePin);
    }

    private void ConvertCurrency()
    {
        Console.WriteLine("""
                          Choose source currency:
                          1 -> GEL
                          2 -> USD
                          3 -> EUR
                          """);
        if (!Enum.TryParse(Console.ReadLine()?.Trim(), out Currency sourceCurrency))
            return;

        Console.WriteLine("""
                          Choose target currency:
                          1 -> GEL
                          2 -> USD
                          3 -> EUR
                          """);
        if (!Enum.TryParse(Console.ReadLine()?.Trim(), out Currency targetCurrency))
            return;

        Console.Write("Enter amount to convert: ");
        if (!double.TryParse(Console.ReadLine(), out var amount))
            return;

        var sourceBalance = GetBalance(sourceCurrency);

        if (amount > sourceBalance)
        {
            Console.WriteLine("Insufficient funds");
            Log.Warning("Insufficient funds");
            return;
        }

        if (!_exchangeRates.TryGetValue((sourceCurrency, targetCurrency), out var rate))
        {
            Console.WriteLine("Invalid currency selection");
            Log.Warning("Invalid currency selection");
            return;
        }

        var convertedAmount = amount * rate;

        SetBalance(sourceCurrency, sourceBalance - amount);
        SetBalance(targetCurrency, GetBalance(targetCurrency) + convertedAmount);

        AddTransaction(TransactionType.Conversion,
            targetCurrency == Currency.GEL ? convertedAmount : 0,
            targetCurrency == Currency.USD ? convertedAmount : 0,
            targetCurrency == Currency.EUR ? convertedAmount : 0);

        Console.WriteLine($"Converted {amount} {sourceCurrency} to {convertedAmount:F2} {targetCurrency}");
        Log.Information("Converted {amount} {sourceCurrency} to {targetCurrency}", amount, convertedAmount, sourceCurrency);
    }
    
    private double GetBalance(Currency currency) =>
        currency switch
        {
            Currency.GEL => currentUser.GetBalanceGEL(),
            Currency.USD => currentUser.GetBalanceUSD(),
            Currency.EUR => currentUser.GetBalanceEUR(),
            _ => 0
        };
    
    private void SetBalance(Currency currency, double value)
    {
        switch (currency)
        {
            case Currency.GEL: 
                currentUser.SetBalanceGEL(value); 
                break;
            case Currency.USD: 
                currentUser.SetBalanceUSD(value); 
                break;
            case Currency.EUR: 
                currentUser.SetBalanceEUR(value); 
                break;
        }
    }
    
    private void AddTransaction(TransactionType type, double gel = 0, double usd = 0, double eur = 0)
    {
        var transaction = new Transaction(DateTime.Now, type, gel, usd, eur);
        currentUser.transactionHistory.Add(transaction);
    }
}