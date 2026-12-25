using System;
using Game.WeaponEntities;
using Modules.Equipments;
using Zenject;

namespace Game
{
    public enum WeaponType
    {
        Hands = 0,
        Mop = 1,
        TrashBag = 2,
        WaterGun = 3,
        Special = 4
    }
    public sealed class WeaponInventoryComponent : IInitializable
    {
        public event Action<WeaponType> ActiveToolChanged;
        
        private readonly Equipment<WeaponType, WeaponEntity> _tools = new();
        public WeaponType ActiveSlot { get; private set; } = WeaponType.Hands;
        public WeaponEntity ActiveTool =>
            _tools.TryGet(ActiveSlot, out var tool)
                ? tool
                : null;
        
        private readonly Settings _settings;

        [Serializable]
        public struct Settings
        {
            public bool HasHandsSlot;
            public bool HasMopSlot;
            public bool HasTrashBagSlot;
            public bool HasWaterGunSlot;
            public bool HasSpecialSlot;
            
            
            public WeaponEntity Hands;
            public WeaponEntity Mop;
            public WeaponEntity TrashBag;
            public WeaponEntity WaterGun;
            public WeaponEntity Special;
        }

        public WeaponInventoryComponent(Settings settings)
        {
            _settings = settings;
        }
        
        public void Initialize()
        {
            if (_settings.HasHandsSlot && _settings.Hands != null)
                _tools.Add(WeaponType.Hands, _settings.Hands);

            if (_settings.HasMopSlot && _settings.Mop != null)
                _tools.Add(WeaponType.Mop, _settings.Mop);

            if (_settings.HasTrashBagSlot && _settings.TrashBag != null)
                _tools.Add(WeaponType.TrashBag, _settings.TrashBag);

            if (_settings.HasWaterGunSlot && _settings.WaterGun != null)
                _tools.Add(WeaponType.WaterGun, _settings.WaterGun);

            if (_settings.HasSpecialSlot && _settings.Special != null)
                _tools.Add(WeaponType.Special, _settings.Special);

            if (ActiveTool != null)
            {
                ActiveTool.Select();
                return;
            }

            foreach (var pair in _tools)
                if (TrySelectActiveSlot(pair.Key))
                    break;
        }
        
        public bool IsSlotEnabled(WeaponType slot)
        {
            return slot switch
            {
                WeaponType.Hands => true,
                WeaponType.Mop => _settings.HasMopSlot,
                WeaponType.TrashBag => _settings.HasTrashBagSlot,
                WeaponType.WaterGun => _settings.HasWaterGunSlot,
                WeaponType.Special => _settings.HasSpecialSlot,
                _ => false
            };
        }

        private void Equip(WeaponEntity tool)
        {
            var previous = TryGetTool(tool.Slot);
            
            if (previous == tool)
                return;

            bool activate = ActiveTool == null || ActiveSlot == tool.Slot;
            if (activate)
                previous?.Deselect();

            _tools.Set(tool.Slot, tool);
            if (!activate)
                return;

            ActiveSlot = tool.Slot;
            tool.Select();
            ActiveToolChanged?.Invoke(ActiveSlot);
        }

        public void TryEquip(WeaponEntity tool)
        {
            if (tool == null)
                throw new ArgumentNullException(nameof(tool));

            if (IsSlotEnabled(tool.Slot))
            {
                Equip(tool);
            }
        }

        public WeaponEntity TryGetTool(WeaponType slot)
        {
            return _tools.TryGet(slot, out var tool) ? tool : null;
        }

        public bool TrySelectActiveSlot(WeaponType slot)
        {
            if ((uint)slot >= (uint)_tools.Capacity || !_tools.TryGet(slot, out var tool) || tool == null || !IsSlotEnabled(slot))
                return false;

            SetActiveSlot(slot);
            return true;
        }
        private void SetActiveSlot(WeaponType slot)
        {
            if (ActiveSlot == slot)
                return;

            ActiveTool?.Deselect();
            ActiveSlot = slot;
            ActiveTool.Select();
            ActiveToolChanged?.Invoke(ActiveSlot);
        }
    }
}
