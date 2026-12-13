using System.Text.Json.Serialization;
using Core.Serialization;

namespace Domain.GeoFeatures.Sync;

[JsonConverter(typeof(CamelCaseEnumConverter<SyncStatus>))]
public enum SyncStatus
{
    New,
    Changed,
    Unchanged,
}
