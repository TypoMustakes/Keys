using System.ComponentModel;
using Models;

namespace Keychain.ViewModels;

public class BookmarkViewModel : INotifyPropertyChanged
{
    private PasswordStore _model;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string? DisplayName
    {
        get => _model.DisplayName;
    }

    public string Path
    {
        get => _model.Path;
    }

    public PasswordStore Model { get => _model; }

    public BookmarkViewModel(PasswordStore item)
    {
        _model = item;
    }

    public BookmarkViewModel(string path, string? displayName = "New Shortcut")
    {
        _model = new PasswordStore
        {
            DisplayName = displayName,
            Path = path,
        };
    }
}
