namespace CoffeeShop.Services;

public sealed class PuzzleService : IPuzzleService
{
    private static readonly int[] SolvedOrder = { 1, 2, 3, 4 };

    public IReadOnlyList<int> CreateShuffledOrder()
    {
        var order = (int[])SolvedOrder.Clone();
        do
        {
            for (var i = order.Length - 1; i > 0; i--)
            {
                var j = Random.Shared.Next(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
        }
        while (order.SequenceEqual(SolvedOrder));
        return order;
    }

    public bool IsSolved(IReadOnlyList<int> order) => order.SequenceEqual(SolvedOrder);
}
