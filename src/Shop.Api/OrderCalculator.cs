namespace Shop.Api;

public static class OrderCalculator
{
    public static decimal Total(decimal price, int quantity)
    {
        return price * quantity;
    }
}