using System.Collections.ObjectModel;
using BatchProcessingSoftware.Core.SolidWorks;
using BatchProcessingSoftwareHost.SolidWorks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchProcessingSoftwareHost.ViewModels;

public partial class MainWindowViewModel(BatchProcessHost host) : ViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<SolidWorksFileDetails> _activeFilesList = new(host.GetActiveFileDirectoryFiles());

    private int _count;

    [ObservableProperty] private string _greeting = "Welcome to Avalonia!";

    public MainWindowViewModel() : this(new BatchProcessHost())
    {
    }

    [RelayCommand]
    private void IncrementValue()
    {
        Greeting = $"New Value is: {++_count}";
    }
}