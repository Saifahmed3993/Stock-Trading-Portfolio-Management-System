using Core.Events;
using Core.Models;

public class ConsoleNotifier
{
    public void Subscribe(Stock stock)
    {
        stock.PriceChanged += OnPriceChanged;
    }

    private void OnPriceChanged(object? sender, PriceChangedEventArgs e)
    {
        var stock = (Stock)sender!;

        Console.ForegroundColor =
            e.NewPrice > e.OldPrice ? ConsoleColor.Green :
            e.NewPrice < e.OldPrice ? ConsoleColor.Red :
            ConsoleColor.Gray;

        Console.WriteLine($"{stock.Symbol}: {e.OldPrice} → {e.NewPrice}");
        Console.ResetColor();
    }
}
