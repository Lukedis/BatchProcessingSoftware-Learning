using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcessingSoftware.ViewModel;

public abstract class ViewModelBase : ObservableObject
{
    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        IgnoreReadOnlyProperties = false,
        IgnoreReadOnlyFields = false,
        WriteIndented = true,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    [JsonIgnore]
    protected string SnapshotJson = string.Empty;

    [JsonIgnore]
    public virtual bool HasChanged => !string.IsNullOrEmpty(SnapshotJson)
                                      && SnapshotJson != JsonSerializer.Serialize(this,GetType(), JsonOptions);

    public void RaiseOnPropertyChanged(string propertyName) => OnPropertyChanged(propertyName);

    /// <summary>
    /// 保存当前状态作为新的快照
    /// </summary>
    public void SaveSnapshot()
    {
        SnapshotJson = CreateSnapshot();

        OnPropertyChanged(nameof(HasChanged));
    }

    /// <summary>
    /// 创建当前对象的 JSON 快照
    /// </summary>
    public string CreateSnapshot() => JsonSerializer.Serialize(this, GetType(), JsonOptions);

    /// <summary>
    /// 恢复快照
    /// </summary>
    public void RestoreSnapshot(string? json = null)
    {
        json ??= SnapshotJson;

        var snapshotObject = JsonSerializer.Deserialize(json, GetType(), JsonOptions);

        if (snapshotObject is null)
            return;

        foreach (var property in GetType().GetProperties())
        {
            if (!property.CanWrite)
                continue;

            if (property.GetCustomAttributes(typeof(JsonIgnoreAttribute), false).Length > 0)
                continue;

            var value = property.GetValue(snapshotObject);

            property.SetValue(this, value);
        }

        OnPropertyChanged(nameof(HasChanged));
    }
}