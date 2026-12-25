using UnityEngine;

namespace Game.GameEntities
{
    public class ToolSwapComponent
    {
        private Transform pointTransform;
        private WeaponInventoryComponent _weaponInventoryComponent;

        public ToolSwapComponent(Transform point, WeaponInventoryComponent weaponInventoryComponent)
        {
            this.pointTransform = point;
            this._weaponInventoryComponent = weaponInventoryComponent;
        }

        public void Swap()
        {
            RaycastHit hit;

            if (Physics.Raycast(pointTransform.position, pointTransform.forward, out hit))
            {
                Debug.Log(hit.transform.name);
                if (hit.transform.gameObject.TryGetComponent(out GameEntity entity) &&
                    entity.TryGet<ToolPrefabComponent>(out ToolPrefabComponent toolPrefab))
                {
                    _weaponInventoryComponent.TryEquip(toolPrefab.GetToolPrefab());
                }
            }
        }
    }
}