using System;

namespace BatchProcessingSoftware.Services;

public class DataBaseFactory(Func<DataBaseService> factory)
{
    public DataBaseService GetDataBaseService(Action<DataBaseService>? configure = null)
    {
        var dataBaseService = factory();
        
        configure?.Invoke(dataBaseService);
        
        return dataBaseService;
    }
}