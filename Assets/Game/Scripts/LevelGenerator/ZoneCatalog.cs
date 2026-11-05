using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ZoneCatalog",
    menuName = "Level Generation/Zone Catalog"
)]
public class ZoneCatalog : SerializedScriptableObject
{
    [OdinSerialize]
    private Dictionary<Zones, List<RoomConfig>> _zones = new();

    public IReadOnlyDictionary<Zones, List<RoomConfig>> Zones => _zones;
    
    public RoomConfig GetRandomRoomConfig(Zones zone)
    {
        System.Random rnd = new System.Random();
        
        return _zones[zone][rnd.Next(_zones[zone].Count)];
    }

    public List<RoomConfig> GetRoomConfigs(Zones zone)
    {
        return new List<RoomConfig>(_zones[zone]);
    }
    
}