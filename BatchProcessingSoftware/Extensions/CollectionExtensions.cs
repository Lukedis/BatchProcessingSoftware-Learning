using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using BatchProcessingSoftware.ViewModel;

namespace BatchProcessingSoftware.Extensions;

public static class CollectionExtensions
{
    extension(ViewModelBase parent)
    {
        public void SetAndObserveEverything<T>(ObservableCollection<T> value, ref ObservableCollection<T> existing,
            string[]? propertyChangedNames = null,
            [CallerMemberName] string caller = "")
        {
            if (value == existing)
                return;

            existing = value;

            // 当集合中的某个对象发生变化
            PropertyChangedEventHandler propertyChangedDelegate = (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(caller))
                    parent.RaiseOnPropertyChanged(caller);

                if (propertyChangedNames is null)
                    return;

                foreach (var propertyChangedName in propertyChangedNames)
                    parent.RaiseOnPropertyChanged(propertyChangedName);
            };

            var properties = existing.OfType<ViewModelBase>();

            foreach (var property in properties)
                property.PropertyChanged += propertyChangedDelegate;

            existing.CollectionChanged += CollectionChangedDelegate;

            propertyChangedDelegate(null, null!);
            return;

            void CollectionChangedDelegate(object? sender, NotifyCollectionChangedEventArgs e)
            {
                foreach (var property in properties)
                {
                    property.PropertyChanged -= propertyChangedDelegate;
                    property.PropertyChanged += propertyChangedDelegate;
                }

                propertyChangedDelegate(null, null!);
            }
        }
    }
}