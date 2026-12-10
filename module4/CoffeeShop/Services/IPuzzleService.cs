namespace CoffeeShop.Services;

public interface IPuzzleService
{
    IReadOnlyList<int> CreateShuffledOrder();
    bool IsSolved(IReadOnlyList<int> order);
}
