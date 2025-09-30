using System.ComponentModel;
using Models;

namespace Keychain.ViewModels;

public class PasswordStoreViewModel : INotifyPropertyChanged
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

    public PasswordStoreViewModel(PasswordStore item)
    {
        _model = item;
    }

    public PasswordStoreViewModel(string path, string? displayName = "New Shortcut")
    {
        _model = new PasswordStore
        {
            DisplayName = displayName,
            Path = path,
        };
    }
}
