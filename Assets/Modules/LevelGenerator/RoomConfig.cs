using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "RoomTypeConfig",
    menuName = "Level Generation/RoomTypeConfig"
)]
public class RoomConfig : ScriptableObject
{
    public RoomType Type;
    public int MaxRoomSquare;
    public int MinRoomSquare;
    
    public bool Islimited;
}