using Shop.Api;
using Xunit;

public sealed class OrderTests
{
    [Theory]
    [InlineData(120, 2, 240)]
    [InlineData(120, 0, 0)]
    public void Total_CalculatesExpectedValue(
        int price, int quantity, int expected)
    {
        decimal actual = OrderCalculator.Total(price, quantity);
        Assert.Equal((decimal)expected, actual);
    }
}