using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab_10.Models;

public class Book : INotifyPropertyChanged
{
    private int _quant;

    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    public int quant
    {
        get => _quant;
        set
        {
            if (_quant != value)
            {
                _quant = value;
                OnPropertyChanged();
            }
        }
    }

    public string info { get; set; } = string.Empty;
    public int BookQuantity { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
