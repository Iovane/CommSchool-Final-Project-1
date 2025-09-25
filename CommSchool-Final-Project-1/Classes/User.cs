namespace CommSchool_Final.Classes;

public class User(
    string firstName,
    string lastName,
    Card cardDetails,
    string pinCode,
    double balanceGEL,
    double balanceUSD,
    double balanceEUR)
{
    public string firstName { get; } = firstName;
    public string lastName { get; } = lastName;
    public Card cardDetails { get; } = cardDetails;
    private string pinCode { get; set; } = pinCode;

    public List<Transaction> transactionHistory { get; set; } = new();
    private double balanceGEL { get; set; } = balanceGEL;
    private double balanceUSD { get; set; } = balanceUSD;
    private double balanceEUR { get; set; } = balanceEUR;

    public string GetPin() => pinCode;
    public void SetPin(string newPin) => pinCode = newPin;
    public double GetBalanceGEL() => balanceGEL;
    public void SetBalanceGEL(double newBalance) => balanceGEL = newBalance;
    public double GetBalanceUSD() => balanceUSD;
    public void SetBalanceUSD(double newBalance) => balanceUSD = newBalance;
    public double GetBalanceEUR() => balanceEUR;
    public void SetBalanceEUR(double newBalance) => balanceEUR = newBalance;
}