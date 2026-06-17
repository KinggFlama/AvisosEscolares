using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AvisosMAUI.ViewModels;

public class BaseViewModel : INotifyPropertyChanged
{
    private bool isBusy;
    private string title = string.Empty;

    public bool IsBusy
    {
        get => isBusy;
        set { isBusy = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsNotBusy)); }
    }

    public bool IsNotBusy => !isBusy;

    public string Title
    {
        get => title;
        set { title = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
