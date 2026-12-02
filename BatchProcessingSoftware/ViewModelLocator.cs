using Avalonia.Controls;
using Avalonia.Controls.Templates;
using BatchProcessingSoftware.View;
using BatchProcessingSoftware.View.ActionsView;
using BatchProcessingSoftware.View.PageViews;
using BatchProcessingSoftware.ViewModel;
using BatchProcessingSoftware.ViewModel.ActionsViewModel;
using BatchProcessingSoftware.ViewModel.PageViewModels;

namespace BatchProcessingSoftware;

public class ViewModelLocator : IDataTemplate
{
    public Control Build(object? data)
    {
        return data switch
        {
            HomePageViewModel vm =>
                new HomePageView { DataContext = vm },

            ProcessPageViewModel vm =>
                new ProcessPageView { DataContext = vm },

            ActionsPageViewModel vm =>
                new ActionsPageView { DataContext = vm },

            MacrosPageViewModel vm =>
                new MacrosPageView { DataContext = vm },

            ReporterPageViewModel vm =>
                new ReporterPageView { DataContext = vm },

            HistoryPageViewModel vm =>
                new HistoryPageView { DataContext = vm },

            JobsPageViewModel vm =>
                new JobPageView { DataContext = vm },

            SettingsPageViewModel vm =>
                new SettingsPageView { DataContext = vm },

            MainWindowViewModel vm =>
                new MainWindowView { DataContext = vm },

            // 子类必须放在父类前面
            PrintSettingsViewModel vm =>
                new PrintSettingsView { DataContext = vm },

            ConfirmDialogViewModel vm =>
                new ConfirmDialogView { DataContext = vm },

            ErrorViewModel vm =>
                new ErrorView { DataContext = vm },

            null =>
                new TextBlock { Text = "ViewModel is null." },

            _ =>
                new TextBlock
                {
                    Text = $"No view for {data.GetType().FullName}"
                }
        };

        #region 反射

        // if (data is null) return null;
        //
        // var viewName = data.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        //
        // var type = Type.GetType(viewName);
        //
        // if (type is null)
        //     return new TextBlock
        //     {
        //         Text = $"未找到对应视图: {viewName}",
        //         Foreground = Brushes.Red,
        //         FontSize = 20,
        //         HorizontalAlignment = HorizontalAlignment.Center,
        //         VerticalAlignment = VerticalAlignment.Center
        //     };
        //
        // var control = Activator.CreateInstance(type) as Control;
        //
        // control!.DataContext = data;
        //
        // return control;

        #endregion
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}