using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BatchProcessingSoftware.Extensions;
using BatchProcessingSoftware.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftware.ViewModel;

public interface ISelectableItemListViewModel
{
    public string Id { get; set; }

    public bool IsNewItem { get; set; }

    public string JobName { get; set; }

    void SaveSnapshot();

    void RestoreSnapshot(string? json = null);
}

public partial class SelectableItemListViewModel<TViewModel>(
    string title,
    DialogService dialogService,
    Func<ObservableCollection<TViewModel>> getList,
    Func<TViewModel> creteNewItem,
    Action<string> deleteItem,
    Action<TViewModel> addItem,
    Action<TViewModel> updateItem) : ViewModelBase
    where TViewModel : class, ISelectableItemListViewModel
{
    #region Properties

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(ListHasItem))]
    private ObservableCollection<TViewModel> _list = [];

    public bool ListHasItem => List.Any();

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(SelectedItem))]
    private string _selectedItemId = "";

    public TViewModel? SelectedItem => List.FirstOrDefault(f => f.Id == SelectedItemId);

    #endregion

    #region Commands

    [RelayCommand]
    public void FetchList()
    {
        List = getList();

        List.CollectionChanged += (_, _) => OnPropertyChanged(nameof(ListHasItem));

        if (List.Count <= 0) return;

        SelectedItemId = List[0].Id;

        foreach (var fileInfo in List)
            fileInfo.SaveSnapshot();
    }

    [RelayCommand]
    private void AddNewItem()
    {
        var newFileInfo = creteNewItem();

        List.Add(newFileInfo);

        SelectedItemId = newFileInfo.Id;
    }

    [RelayCommand]
    private async Task DeleteItemAsync(string id)
    {
        if (List.All(x => x.Id != id))
            return;

        // If user selected to remove from UI (via Confirm dialog)
        if (await DeleteItemFromUiAsync(id))
            // Delete from database
            deleteItem(id);
    }

    [RelayCommand]
    private async Task CancelItemAsync()
    {
        if (SelectedItem == null) return;

        if (SelectedItem.IsNewItem)
            await DeleteItemFromUiAsync(SelectedItem.Id, false);
        else
            SelectedItem.RestoreSnapshot();
    }

    [RelayCommand]
    private void SaveItem()
    {
        // Ignore if no selection
        if (SelectedItem == null)
            return;

        // If the selected item is new...
        if (SelectedItem.IsNewItem)
            addItem(SelectedItem);
        else
            updateItem(SelectedItem);

        // Flag new item as not new
        SelectedItem.IsNewItem = false;
        SelectedItem.SaveSnapshot();
    }

    private async Task<bool> DeleteItemFromUiAsync(string id, bool requiresConfirmation = true)
    {
        var index = List.FindIndex(x => x.Id == id);

        if (index == -1) return false;

        if (requiresConfirmation)
        {
            var confirmViewModel = new ConfirmDialogViewModel
            {
                Title = $"{title}",
                Message = $"你确定要删除吗' {List[index].JobName}'?",
                CancelText = "取消",
                ConfirmText = "确定"
            };

            await dialogService.ShowDialog(confirmViewModel);

            // Ignore if we clicked cancel
            if (!confirmViewModel.IsConfirmed)
                return false;
        }

        // Remove item
        List.RemoveAt(index);

        // Select the item below the deleted one
        if (index > 0)
            index--;

        if (List.Count > 0)
            SelectedItemId = List[index].Id;

        return true;
    }

    #endregion
}