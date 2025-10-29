using System.ComponentModel;
using Models;

namespace Keychain.ViewModels;

public class BookmarkViewModel : INotifyPropertyChanged
{
    private Bookmark _model;
    public event PropertyChangedEventHandler? PropertyChanged;

    public string? DisplayName
    {
        get => _model.DisplayName;
    }

    public string Path
    {
        get => _model.Path;
    }

    public Bookmark Model { get => _model; }

    public BookmarkViewModel(Bookmark item)
    {
        _model = item;
    }

    public BookmarkViewModel(string path, string? displayName = "New Shortcut")
    {
        _model = new Bookmark
        {
            DisplayName = displayName,
            Path = path,
        };
    }
}
