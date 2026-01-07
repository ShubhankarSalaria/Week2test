public class IncomeTransaction : Transaction
{
    public string Source { get; set; }

    public IncomeTransaction(int id, DateTime date, decimal amount, string description, string source)
        : base(id, date, amount, description)
    {
        Source = source;
    }

    /// <summary>
    /// summary for the income is fetched from here
    /// </summary>
    /// <returns>summary</returns>
    public override string GetSummary()
    {
        return $"[INCOME] {Date} | Amount: {Amount} | Source: {Source}";
    }
}