using BatchProcessingSoftware.Enum;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel.ActionsViewModel;

public partial class DrawingTemplateViewModel : ActionViewModel
{
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string? _currentTemplatePath;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(HasChanged))]
    private string? _newTemplatePath;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChanged))]
    [NotifyPropertyChangedFor(nameof(CurrentDrawingTemplatePathIsVisible))]
    [NotifyPropertyChangedFor(nameof(NewTemplatePathIsVisible))]
    private DrawingTemplateOperation _operation;

    public bool CurrentDrawingTemplatePathIsVisible => Operation is DrawingTemplateOperation.Replace;

    public bool NewTemplatePathIsVisible => Operation is not DrawingTemplateOperation.Reload;
}