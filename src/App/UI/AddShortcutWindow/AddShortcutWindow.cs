using Adw;
using Keychain.ViewModels;

namespace Keychain.UI;

public class AddShortcutWindow
{
    private readonly PasswordStoreShortcutCollection shortcuts;
    public Dialog Dialog { get; }
    private const string dialogId = "add_shortcut_dialog";
    private Gtk.Button? closeButton;
    private const string closeButtonId = "close_button";
    private Gtk.Button? iconPickerButton;
    private const string iconPickerButtonId = "icon_picker_button";
    private EntryRow? displayNameEntryRow;
    private const string displayNameEntryRowId = "display_name_entry_row";
    private ActionRow? folderActionRow;
    private const string folderActionRowId = "folder_action_row";
    private Gtk.Button? browseButton;
    private const string browseButtonId = "folder_browse_button";
    private Gtk.Button? clearSelectedFolderButton;
    private const string clearSelectedFolderButtonId = "clear_selected_folder_button";
    private Gtk.Button? saveButton;
    private const string saveButtonId = "save_button";

    public AddShortcutWindow(PasswordStoreShortcutCollection shortcuts)
    {
        this.shortcuts = shortcuts;
        var builder = new Gtk.Builder("Keychain.UI.AddShortcutWindow.AddShortcutWindow.xml");

        Dialog = builder.GetObject(dialogId) as Dialog;
        if (Dialog == null)
        {
            throw new NullReferenceException("Failed to load embedded resource AddShortcutWindow.xml");
        }

        try
        {

            closeButton = builder.GetObject(closeButtonId) as Gtk.Button;
            if (closeButton == null)
            {
                throw new NullReferenceException(closeButtonId);
            }
            closeButton.OnClicked += Close;

            iconPickerButton = builder.GetObject(iconPickerButtonId) as Gtk.Button;
            if (iconPickerButton == null)
            {
                throw new NullReferenceException(iconPickerButtonId);
            }
            iconPickerButton.OnClicked += OpenIconPicker;

            displayNameEntryRow = builder.GetObject(displayNameEntryRowId) as EntryRow;
            if (displayNameEntryRow == null)
            {
                throw new NullReferenceException(displayNameEntryRowId);
            }
    
            folderActionRow = builder.GetObject(folderActionRowId) as ActionRow;
            if (folderActionRow == null)
            {
                throw new NullReferenceException(folderActionRowId);
            }

            clearSelectedFolderButton = builder.GetObject(clearSelectedFolderButtonId) as Gtk.Button;
            if (clearSelectedFolderButton == null)
            {
                throw new NullReferenceException(clearSelectedFolderButtonId);
            }
            clearSelectedFolderButton.OnClicked += ClearSelectedFolder;

            browseButton = builder.GetObject(browseButtonId) as Gtk.Button;
            if (browseButton == null)
            {
                throw new NullReferenceException(browseButtonId);
            }
            browseButton.OnClicked += BrowseFolder;

            saveButton = builder.GetObject(saveButtonId) as Gtk.Button;
            if (saveButton == null)
            {
                throw new NullReferenceException(saveButtonId);
            }
            saveButton.OnClicked += (sender, e) => CreateShortcut();
        }
        catch (NullReferenceException e)
        {
            throw new Exception($"Failed to load UI element: {e.Message}");
        }
    }

    private void CreateShortcut()
    {
        if (displayNameEntryRow == null || browseButton == null || iconPickerButton == null)
            return;

        var displayName = displayNameEntryRow.GetText();
        var path = ((ButtonContent)browseButton.Child).Label;
        var iconName = iconPickerButton.Label;

        if (string.IsNullOrWhiteSpace(displayName) || path.Equals("Browse") || string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(iconName))
            return;

        shortcuts.Add(path, displayName, iconName);
        Dialog.Close();
    }

    private void OpenIconPicker(object sender, EventArgs e)
    {
        var chooser = new Gtk.EmojiChooser();
        chooser.SetParent(iconPickerButton);
        chooser.OnEmojiPicked += (s, e) =>
        {
            iconPickerButton.Label = e.Text;
        };
        chooser.Show();
    }

    private void Close(object sender, EventArgs e)
    {
        Dialog.Close();
    }

    private void ClearSelectedFolder(object sender, EventArgs e)
    {
        var buttonContent = (ButtonContent)browseButton.Child;
        buttonContent.Label = "Browse";
        clearSelectedFolderButton.Sensitive = false;
    }

    private async void BrowseFolder(object sender, EventArgs e)
    {
        var fileDialog = new Gtk.FileDialog();
        var selectedFolder = await fileDialog.SelectFolderAsync((Window)Dialog.Parent.Parent);
        if (selectedFolder != null)
        {
            var buttonContent = (ButtonContent)browseButton.Child;
            buttonContent.Label = selectedFolder.GetPath();
            clearSelectedFolderButton.Sensitive = true;
        }
    }
}
