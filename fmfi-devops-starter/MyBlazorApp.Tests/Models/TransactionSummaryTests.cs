using MyBlazorApp.DatabaseModel;
using MyBlazorApp.Services;
using FluentAssertions;
using Xunit;

namespace MyBlazorApp.Tests.Models;

public class TransactionSummaryTests
{
    [Theory]
    [InlineData(100, "Income")]
    [InlineData(-50, "Expense")]
    [InlineData(0, "Neutral")]
    public void Kind_ClassifiesByAmountSign(decimal amount, string expected) =>
        TransactionSummary.Kind(new Transaction { Amount = amount }).Should().Be(expected);
}