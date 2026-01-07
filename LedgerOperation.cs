
using System.Collections.Generic;
public static class LedgerOps
{
    /// <summary>
    /// implementation for the adding of the entry
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="transaction"></param>
    /// <param name="entry"></param>
    public static void AddEntry<T>(List<T> transaction , T entry) where T : Transaction
    {
        transaction.Add(entry);
    }
    /// <summary>
    /// implementation for calculating the total transaction amount
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="transactions"></param>
    /// <returns>return the total amount</returns>
    public static decimal CalculateTotal<T>(List<T> transactions)where T : Transaction
    {
        decimal total = 0 ; 
        foreach( T t in transactions)
        {
            total +=t.Amount;
        }
        return total;
    }
    /// <summary>
    /// implementation for getting transcation as per date
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="transactions"></param>
    /// <param name="date"></param>
    /// <returns>result of the list</returns>
     public static List<T> GetTransactionsByDate<T>(List<T> transactions, DateTime date)
        where T : Transaction
    {
         List<T> result = new List<T>();

            foreach (T t in transactions)
            {
                if (t.Date.Date == date.Date)
                {
                    result.Add(t);
                }
            }

            return result;
    }
}