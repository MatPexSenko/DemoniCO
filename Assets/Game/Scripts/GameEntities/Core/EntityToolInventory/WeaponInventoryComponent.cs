using System;
using Modules.Equipments;
using UnityEngine;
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
        public event Action ActiveToolChanged;
        
        private readonly Equipment<WeaponType, WeaponTool> _tools = new();
        public WeaponType ActiveSlot { get; private set; } = WeaponType.Hands;
        public WeaponTool ActiveTool =>
            _tools.TryGet(ActiveSlot, out var tool)
                ? tool
                : null;
        
        private readonly Settings _settings;

        [Serializable]
        public struct Settings
        {
            public bool HasMopSlot;
            public bool HasTrashBagSlot;
            public bool HasWaterGunSlot;
            public bool HasSpecialSlot;
            
            public WeaponTool Hands;
            public WeaponTool Mop;
            public WeaponTool TrashBag;
            public WeaponTool WaterGun;
            public WeaponTool Special;
        }

        public WeaponInventoryComponent(Settings settings)
        {
            _settings = settings;
            
            _tools.Add(WeaponType.Mop, _settings.Mop);
        }
        
        public void Initialize()
        {
            _tools.Add(WeaponType.Hands, _settings.Hands);
            
            if (_settings.HasMopSlot)
                _tools.Add(WeaponType.Mop, _settings.Mop);
            if (_settings.HasTrashBagSlot)
                _tools.Add(WeaponType.TrashBag, _settings.TrashBag);
            if (_settings.HasWaterGunSlot)
                _tools.Add(WeaponType.WaterGun, _settings.WaterGun);
            if (_settings.HasSpecialSlot)
                _tools.Add(WeaponType.Special, _settings.Special);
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

        private void Equip(WeaponTool tool)
        {
            var previous = TryGetTool(tool.Slot);
            
            if (previous != tool)
            {
                previous.Drop();
                ActiveToolChanged?.Invoke();
            }
            _tools.Set(tool.Slot, tool);
        }

        public void TryEquip(WeaponTool tool)
        {
            if (tool == null)
                throw new ArgumentNullException(nameof(tool));

            if (IsSlotEnabled(tool.Slot))
            {
                Equip(tool);
            }
        }

        public WeaponTool TryGetTool(WeaponType slot)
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

            ActiveSlot = slot;
            
            Debug.Log(ActiveSlot + " is now active");
            ActiveToolChanged?.Invoke();
        }
    }
}