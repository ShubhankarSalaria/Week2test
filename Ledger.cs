using System.Collections.Generic;

public class Ledger<T> where T : Transaction
{
    private List<T> transactions = new List<T>();

    public void AddEntry(T entry)
    {
        LedgerOps.AddEntry(transactions, entry);
    }

    public decimal CalculateTotal()
    {
        return LedgerOps.CalculateTotal(transactions);
    }

    public List<T> GetTransactionsByDate(DateTime date)
    {
        return LedgerOps.GetTransactionsByDate(transactions, date);
    }
}