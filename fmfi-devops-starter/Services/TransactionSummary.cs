using MyBlazorApp.DatabaseModel;

namespace MyBlazorApp.Services;

public static class TransactionSummary
{
    public static string Kind(Transaction t) =>
    t.Amount > 0 ? "Income" : t.Amount < 0 ? "Expense" : "Neutral";

}