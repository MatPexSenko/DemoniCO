// using UnityEngine;
//
// namespace Game.GameEntities
// {
//     public class ToolSwapComponent
//     {
//         private Transform pointTransform;
//         private WeaponInventoryComponent _WeaponInventoryComponent;
//
//         public ToolSwapComponent(Transform point, WeaponInventoryComponent weaponInventoryComponent)
//         {
//             this.pointTransform = point;
//             this._WeaponInventoryComponent = weaponInventoryComponent;
//         }
//
//         public void Swap()
//         {
//             RaycastHit hit;
//
//             if (Physics.Raycast(pointTransform.position, pointTransform.forward, out hit))
//             {
//                 Debug.Log(hit.transform.name);
//                 if (hit.transform.gameObject.TryGetComponent(out GameEntity entity) &&
//                     entity.TryGet<ToolPrefabComponent>(out ToolPrefabComponent toolPrefab))
//                 {
//                     _WeaponInventoryComponent.TryEquip(toolPrefab.GetToolPrefab());
//                 }
//             }
//         }
//     }
// }