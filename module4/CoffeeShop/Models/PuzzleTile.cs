using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CoffeeShop.Models;

public class PuzzleTile : ObservableObject
{
    public PuzzleTile(int imageNumber)
    {
        ImageNumber = imageNumber;
        using var stream = AssetLoader.Open(new Uri($"avares://CoffeeShop/Assets/Puzzle/{imageNumber}.png"));
        Image = new Bitmap(stream);
    }

    public int ImageNumber { get; }

    public Bitmap Image { get; }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
