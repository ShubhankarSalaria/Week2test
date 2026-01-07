using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Ledger<IncomeTransaction> incomeLedger = new Ledger<IncomeTransaction>();
        Ledger<ExpenseTransaction> expenseLedger = new Ledger<ExpenseTransaction>();

        int choice;

        do
        {

            Console.WriteLine("\n--- PETTY CASH LEDGER MENU ---");
            Console.WriteLine("1. Add Income");
            Console.WriteLine("2. Add Expense");
            Console.WriteLine("3. Enter Date");
            Console.WriteLine("4. View Summary & Exit");
            Console.Write("Enter choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:


                    Console.Write("Enter Amount: ");
                    decimal incomeAmount = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("Enter Source: ");
                    string source = Console.ReadLine();

                    Console.Write("Enter id: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter description: ");
                    string descp = Console.ReadLine();
                    incomeLedger.AddEntry(
                        new IncomeTransaction(
                            id,
                            DateTime.Now,
                            incomeAmount,
                            descp,
                            source
                        )
                    );
                    Console.WriteLine("Income added successfully.");
                    break;

                case 2:
                    Console.Write("Enter Amount: ");
                    decimal expenseAmount = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("Enter Category: ");
                    string category = Console.ReadLine();

                    Console.Write("Enter id: ");
                    int eid = int.Parse(Console.ReadLine());

                    Console.Write("Enter description: ");
                    string edescp = Console.ReadLine();

                    expenseLedger.AddEntry(
                        new ExpenseTransaction(
                            eid,
                            DateTime.Now,
                            expenseAmount,
                            edescp,
                            category
                        )
                    );
                    Console.WriteLine("Expense added successfully.");
                    break;

                case 3:
                    Console.Write("Enter date (yyyy-mm-dd): ");
                    DateTime inputDate = DateTime.Parse(Console.ReadLine());

                    Console.WriteLine("\nIncome Transactions:");
                    foreach (var i in incomeLedger.GetTransactionsByDate(inputDate))
                    {
                        Console.WriteLine(i.GetSummary());
                    }

                    Console.WriteLine("\nExpense Transactions:");
                    foreach (var e in expenseLedger.GetTransactionsByDate(inputDate))
                    {
                        Console.WriteLine(e.GetSummary());
                    }
                    break;

                case 4:
                    Console.WriteLine("\nExiting and showing summary...");
                    break;

                
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

        } while (choice != 4);

        // 🔹 FINAL SUMMARY
        decimal totalIncome = incomeLedger.CalculateTotal();
        decimal totalExpense = expenseLedger.CalculateTotal();

        Console.WriteLine("\n----- FINAL SUMMARY -----");
        Console.WriteLine($"Total Income   : {totalIncome}");
        Console.WriteLine($"Total Expense  : {totalExpense}");
        Console.WriteLine($"Net Balance    : {totalIncome - totalExpense}");
    }
}