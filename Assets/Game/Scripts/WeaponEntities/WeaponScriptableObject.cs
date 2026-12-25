using UnityEngine;

namespace Game.WeaponEntities
{
    [CreateAssetMenu(menuName = "Cleaning Tools", 
        fileName = "CleaningToolScriptableObject")]
    public class WeaponScriptableObject : ScriptableObject
    {
        public int ToolHealth;
        
        public WeaponType weaponType;
        
        public GameObject ToolPickUpPrefab;
    }
}