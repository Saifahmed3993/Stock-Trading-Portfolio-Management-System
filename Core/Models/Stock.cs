
namespace Core.Models;

using Core.Events;

public class Stock
{
    private decimal price;               // Field
    public const decimal MinPrice = 1m;  // Constant

    public string Symbol { get; }         // Property

    public decimal Price
    {
        get => price;
        private set => price = value < MinPrice ? MinPrice : value;
    }

    public event EventHandler<PriceChangedEventArgs>? PriceChanged;

    public Stock(string symbol, decimal initialPrice)
    {
        Symbol = symbol;
        Price = initialPrice;
    }

    public void UpdatePrice(decimal percentage)
    {
        decimal oldPrice = Price;
        Price = Math.Round(Price * percentage, 2);

        PriceChanged?.Invoke(this,
            new PriceChangedEventArgs(oldPrice, Price));
    }
}
