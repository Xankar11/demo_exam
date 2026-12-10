using System.Collections.ObjectModel;
using CoffeeShop.Models;
using CoffeeShop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CoffeeShop.ViewModels;

public partial class PuzzleViewModel : ViewModelBase
{
    private readonly IPuzzleService _puzzleService;
    private int? _selectedIndex;

    public PuzzleViewModel(IPuzzleService puzzleService)
    {
        _puzzleService = puzzleService;
        for (var i = 0; i < 4; i++)
        {
            Tiles.Add(new PuzzleTile(i + 1));
        }
        Shuffle();
    }

    public ObservableCollection<PuzzleTile> Tiles { get; } = new();

    public PuzzleTile TopLeft => Tiles[0];
    public PuzzleTile TopRight => Tiles[1];
    public PuzzleTile BottomLeft => Tiles[2];
    public PuzzleTile BottomRight => Tiles[3];

    [ObservableProperty]
    private string _statusText = string.Empty;

    public IReadOnlyList<int> GetOrder() => Tiles.Select(tile => tile.ImageNumber).ToArray();

    public void Shuffle()
    {
        var order = _puzzleService.CreateShuffledOrder();
        for (var i = 0; i < Tiles.Count; i++)
        {
            Tiles[i] = new PuzzleTile(order[i]);
        }
        _selectedIndex = null;
        StatusText = "Выберите два фрагмента, чтобы поменять их местами.";
        OnPropertyChanged(nameof(TopLeft));
        OnPropertyChanged(nameof(TopRight));
        OnPropertyChanged(nameof(BottomLeft));
        OnPropertyChanged(nameof(BottomRight));
    }

    [RelayCommand]
    private void SelectTile(object? parameter)
    {
        int index;
        if (parameter is int directIndex)
        {
            index = directIndex;
        }
        else if (!int.TryParse(parameter?.ToString(), out index))
        {
            return;
        }

        if (index < 0 || index >= Tiles.Count)
        {
            return;
        }

        if (_selectedIndex is null)
        {
            _selectedIndex = index;
            Tiles[index].IsSelected = true;
            StatusText = "Выбран фрагмент. Выберите второй фрагмент для обмена.";
            return;
        }

        if (_selectedIndex == index)
        {
            _selectedIndex = null;
            Tiles[index].IsSelected = false;
            StatusText = "Выбор снят. Выберите два фрагмента для обмена.";
            return;
        }

        var firstIndex = _selectedIndex.Value;
        (Tiles[firstIndex], Tiles[index]) = (Tiles[index], Tiles[firstIndex]);
        Tiles[firstIndex].IsSelected = false;
        Tiles[index].IsSelected = false;
        _selectedIndex = null;
        StatusText = "Фрагменты поменяны местами. Соберите изображение: 1, 2 / 3, 4.";
        OnPropertyChanged(nameof(TopLeft));
        OnPropertyChanged(nameof(TopRight));
        OnPropertyChanged(nameof(BottomLeft));
        OnPropertyChanged(nameof(BottomRight));
    }

    [RelayCommand]
    private void ShufflePuzzle() => Shuffle();
}
