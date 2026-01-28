using Core.Enums;
using Core.Models;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Stock Trading System Started ===");

        // 1️⃣ Create stock
        Stock apple = new Stock("AAPL", 150m);

        // 2️⃣ Subscribe to price change event
        var notifier = new ConsoleNotifier();
        notifier.Subscribe(apple);

        // 3️⃣ Create services
        Portfolio portfolio = new Portfolio();
        TradeService tradeService = new TradeService();

        // 4️⃣ Subscribe to delegate
        tradeService.OnTradeExecuted += trade =>
        {
            portfolio.AddTrade(trade);
            Console.WriteLine(
                $"TRADE EXECUTED → {trade.Type} | Qty: {trade.Quantity} | Total: {trade.TotalValue}"
            );
        };

        Console.WriteLine("Updating stock price...");
        apple.UpdatePrice(1.10m); // 🔥 ده هيشغّل EVENT

        Console.WriteLine("Executing trade...");
        tradeService.ExecuteTrade(
            new Trade(apple, 10, TradeType.Buy)
        );

        Console.WriteLine("=== Program Finished ===");
        Console.ReadKey();
    }
}
