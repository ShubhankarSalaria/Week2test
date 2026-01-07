/// <summary>
/// abstraction class for 
/// </summary>
public abstract class Transaction : IReportable
{

    // property of the abstract class
    public int Id {get; set;}
    public DateTime Date {get; set;} 
    public decimal Amount {get;  set;}
    public string Description{get; set;}

    // constructor is protected so that the inherted class can only access it 
    protected Transaction(int id, DateTime date, decimal amount, string description)
    {
        Id = id;
        Date = date;
        Amount = amount;
        Description = description;
    }
    public abstract string GetSummary();
}