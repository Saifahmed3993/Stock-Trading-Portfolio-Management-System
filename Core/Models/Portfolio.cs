
namespace Core.Models;

public class Portfolio
{
    private Trade[] trades = new Trade[10];
    private int index = 0;

    public Trade this[int i] => trades[i]; // Indexer

    public void AddTrade(Trade trade)
    {
        trades[index++] = trade;
    }

    public static decimal operator +(Portfolio p1, Portfolio p2)
    {
        decimal total = 0;

        foreach (var t in p1.trades)
            if (t != null) total += t.TotalValue;

        foreach (var t in p2.trades)
            if (t != null) total += t.TotalValue;

        return total;
    }
}