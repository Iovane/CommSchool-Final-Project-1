namespace CommSchool_Final.Classes;

public class Transaction(
    DateTime transactionDate,
    TransactionType transactionType,
    double amountGel,
    double amountUsd,
    double amountEur)
{
    private DateTime transactionDate { get; } = transactionDate;
    private TransactionType transactionType { get; } = transactionType;
    private double amountGEL { get; } = amountGel;
    private double amountUSD { get; } = amountUsd;
    private double amountEUR { get; } = amountEur;

    public override string ToString()
    {
        return $"""
                transactionDate: {transactionDate},
                transactionType: {transactionType},
                amountGEL: {amountGEL},
                amountUSD: {amountUSD},
                amountEUR: {amountEUR}
                """;
    }
}