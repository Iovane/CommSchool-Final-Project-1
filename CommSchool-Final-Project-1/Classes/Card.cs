namespace CommSchool_Final.Classes;

public class Card(string cardNumber, string expirationDate, int cvc)
{
    public string cardNumber { get; } = cardNumber;
    public string expirationDate { get; } = expirationDate;
    public int cvc { get; } = cvc;
    
}