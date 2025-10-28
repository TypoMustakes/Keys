namespace Keychain.ViewModels;

using Adw;
using Gtk;
using Logic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

public class BookmarkCollection : ObservableCollection<BookmarkViewModel>
{
    private readonly ICollectionsService _passwordStoreService;

    private readonly PreferencesGroup shortcutsGroup;
    private Dictionary<BookmarkViewModel, ActionRow> itemToRowMap = new();

    public BookmarkCollection(PreferencesGroup shortcutsGroup, ICollectionsService passwordStoreService)
        : base()
    {
        this.shortcutsGroup = shortcutsGroup;
        _passwordStoreService = passwordStoreService;
        CollectionChanged += OnCollectionChanged;

        // Initialize from existing stores
        foreach (var store in _passwordStoreService.GetAll())
        {
            Add(new BookmarkViewModel(store));
        }
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                foreach (BookmarkViewModel item in e.NewItems)
                {
                    var row = CreateShortcutRow(item);
                    itemToRowMap[item] = row;
                    shortcutsGroup.Add(row);

                    // Subscribe to property changes for reactive updates  
                    item.PropertyChanged += (sender, args) => UpdateRowFromItem(item, ref row);
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                foreach (BookmarkViewModel item in e.OldItems)
                {
                    if (itemToRowMap.TryGetValue(item, out var row))
                    {
                        shortcutsGroup.Remove(row);
                        itemToRowMap.Remove(item);
                    }
                }
                break;

            case NotifyCollectionChangedAction.Reset:
                foreach (var row in itemToRowMap.Values)
                {
                    shortcutsGroup.Remove(row);
                }
                itemToRowMap.Clear();
                break;
        }
    }

    private ActionRow CreateShortcutRow(BookmarkViewModel shortcut)
    {
        var row = new ActionRow();
        UpdateRowFromItem(shortcut, ref row);

        row.SetActivatable(true);
        row.OnActivated += (sender, args) =>
        {
            Console.WriteLine($"[DEBUG] Opening: {shortcut.Path}");
        };

        return row;
    }

    private void UpdateRowFromItem(BookmarkViewModel shortcut, ref ActionRow row)
    {
        row.SetTitle(shortcut.DisplayName);
        row.SetSubtitle(shortcut.Path);

        // Edit button
        var edit = new Button();
        edit.AddCssClass("flat");
        edit.SetValign(Align.Center);
        edit.IconName = "document-edit-symbolic";
        row.AddSuffix(edit);
    }  

    public void Add(string path, string? displayName = null)
    {
        BookmarkViewModel item = new BookmarkViewModel(path, displayName);
        if (_passwordStoreService.Create(item.Model))
        {
            Add(item);
        }
    }
}