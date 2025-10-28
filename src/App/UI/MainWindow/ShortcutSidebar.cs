using Adw;
using Keychain.ViewModels;
using Logic;

namespace Keychain.UI;

public partial class MainWindow
{
    private const string DEFAULT_SHORTCUT_NAME = "Keychain";
    private readonly IPasswordStoreService passwordStoreService;

    private PreferencesGroup shortcutsGroup;
    private PasswordStoreShortcutCollection shortcuts;
    private const string shortcutsGroupId = "shortcuts_group";
    private const string addShortcutButtonId = "add_shortcut_button";

    private void OnAddShortcutClicked(object sender, EventArgs e)
    {
        var dialog = new AddShortcutWindow(shortcuts).Dialog;
        dialog.Present(Window);
    }

    private void LoadDefaultShortcuts()
    {
        shortcuts.Add(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "/.password_store", DEFAULT_SHORTCUT_NAME);
    }

    // private void UpdateShortcutName(PasswordStoreViewModel shortcut, string newName)
    // {
    //     shortcut.DisplayName = newName; // This will automatically update the UI row  
    // }
}
