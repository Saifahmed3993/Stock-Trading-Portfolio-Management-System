using Core.Delegates;
using Core.Models;

public class TradeService
{
    public TradeExecutedHandler? OnTradeExecuted;

    public void ExecuteTrade(Trade trade)
    {
        OnTradeExecuted?.Invoke(trade);
    }
}
