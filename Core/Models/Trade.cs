using Core.Enums;
namespace Core.Models;

public class Trade
{
    public Stock Stock { get; }
    public int Quantity { get; }
    public TradeType Type { get; }

    public decimal TotalValue => Stock.Price * Quantity;

    public Trade(Stock stock, int quantity, TradeType type)
    {
        Stock = stock;
        Quantity = quantity;
        Type = type;
    }
}
