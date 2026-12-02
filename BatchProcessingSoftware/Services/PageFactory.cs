using System;
using BatchProcessingSoftware.ViewModel;

namespace BatchProcessingSoftware.Services;

public class PageFactory(Func<Type, ViewModelBase> factory)
{
    public T GetViewModel<T>(Action<T>? initializer = null) where T : ViewModelBase
    {
        var viewModel = (T)factory(typeof(T));

        initializer?.Invoke(viewModel);

        return viewModel;
    }
}