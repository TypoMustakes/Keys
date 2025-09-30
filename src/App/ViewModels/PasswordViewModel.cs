using System.ComponentModel;
using Models;

namespace Keychain.ViewModels;

public class PasswordViewModel : INotifyPropertyChanged
{
    private Password _model { get; }
    public event PropertyChangedEventHandler? PropertyChanged;

    public Password Model { get => _model; }

    public string Name
    {
        get => _model.Name;
    }

    public PasswordViewModel(Password item)
    {
        _model = item;
    }

    public PasswordViewModel(string name)
    {
        _model = new Password
        {
            Name = name,
        };
    }
}
