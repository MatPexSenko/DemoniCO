using UnityEngine;
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Game.WeaponEntities;
using Sirenix.OdinInspector;
using Zenject;
#endif

namespace Game.GameEntities
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Game/Debug/Game Entity Debug")]
    public sealed class GameEntityDebug : MonoBehaviour
    {
#if UNITY_EDITOR
        private GameEntity _entity;
        private DiContainer _container;
        private readonly Dictionary<Type, object> _models = new();
        private static readonly WeaponType[] Slots = (WeaponType[])Enum.GetValues(typeof(WeaponType));

        private bool IsReady
        {
            get
            {
                if (!Application.isPlaying) return false;
                if (!_entity) _entity = GetComponent<GameEntity>();
                return _entity && _entity.Initialized && _entity.Container != null;
            }
        }

        [ShowInInspector, ReadOnly, HideIf(nameof(IsReady))]
        private string Status => !Application.isPlaying ? "Enter Play Mode to inspect this entity."
            : !_entity ? "GameEntity is missing." : "Waiting for GameEntity initialization.";

        // Inspect only bindings owned by this entity, never the scene or project context.
        private T Model<T>() where T : class
        {
            if (!IsReady) return null;
            if (_container != _entity.Container)
            {
                _models.Clear();
                _container = _entity.Container;
            }

            if (_models.TryGetValue(typeof(T), out var cached)) return (T)cached;
            if (!_container.HasBindingId(typeof(T), null, InjectSources.Local)) return null;
            if (!_entity.TryGet<T>(out var component)) return null;
            _models.Add(typeof(T), component);
            return component;
        }

        private HealthComponent Health => Model<HealthComponent>();
        private bool HasHealth => Health != null;
        private bool HasTeam => Model<TeamComponent>() != null;
        private bool HasMotor => Model<CharacterMotor>() != null;
        private bool HasTransform => Model<TransformComponent>() != null;
        private bool HasStats => Model<StatsComponent>() != null;
        private bool HasPickup => Model<ToolPrefabComponent>() != null;

        [BoxGroup("Health"), ShowInInspector, ShowIf(nameof(HasHealth)), DelayedProperty]
        private int CurrentHealth
        {
            get => Health?.Current ?? 0;
            set => Health?.SetCurrentForDebug(value);
        }

        [BoxGroup("Health"), ShowInInspector, ShowIf(nameof(HasHealth)), DelayedProperty]
        private int MaxHealth
        {
            get => Health?.Max ?? 0;
            set => Health?.SetMaxForDebug(value);
        }

        [BoxGroup("Entity"), ShowInInspector, ShowIf(nameof(HasTeam))]
        private TeamType Team
        {
            get => Model<TeamComponent>()?.Team ?? default;
            set => Model<TeamComponent>()?.SetTeam(value);
        }

        [BoxGroup("Entity"), ShowInInspector, ShowIf(nameof(HasMotor))]
        private float Speed
        {
            get => Model<CharacterMotor>()?.Speed ?? 0;
            set { if (Model<CharacterMotor>() is { } motor) motor.Speed = value; }
        }

        [BoxGroup("Entity"), ShowInInspector, ShowIf(nameof(HasTransform))]
        private Vector3 Position
        {
            get => Model<TransformComponent>()?.Position ?? default;
            set { if (Model<TransformComponent>() is { } model) model.Position = value; }
        }

        [BoxGroup("Entity"), ShowInInspector, ShowIf(nameof(HasTransform))]
        private Vector3 Rotation
        {
            get => Model<TransformComponent>()?.Rotation.eulerAngles ?? default;
            set { if (Model<TransformComponent>() is { } model) model.Rotation = Quaternion.Euler(value); }
        }

        [BoxGroup("Entity"), ShowInInspector, ShowIf(nameof(HasPickup)), ReadOnly]
        private WeaponTool PickupPrefab => Model<ToolPrefabComponent>()?.GetToolPrefab();

        [ShowInInspector, ShowIf(nameof(HasStats)), HideReferenceObjectPicker]
        private StatsComponent Stats => Model<StatsComponent>();

        private WeaponInventoryComponent Inventory => Model<WeaponInventoryComponent>();
        private WeaponEntity Weapon => Inventory?.ActiveTool;
        private bool HasInventory => Inventory != null;
        private bool HasWeapon => Weapon != null;
        private bool EmptyInventory => HasInventory && !HasWeapon;
        private bool SelectionMismatch => HasWeapon && !Weapon.IsSelectedForDebug;

        private IEnumerable<WeaponType> AvailableSlots()
        {
            var inventory = Inventory;
            if (inventory == null) yield break;
            foreach (var slot in Slots)
                if (inventory.IsSlotEnabled(slot) && inventory.TryGetTool(slot) != null)
                    yield return slot;
        }

        private string SlotStatus(WeaponType slot)
        {
            var inventory = Inventory;
            if (inventory == null) return string.Empty;
            if (!inventory.IsSlotEnabled(slot)) return "Disabled";
            var item = inventory.TryGetTool(slot);
            if (item == null) return "Empty";
            if (item != inventory.ActiveTool) return item.IsSelectedForDebug ? "Still selected" : "Ready";
            return item.IsSelectedForDebug ? "Active" : "Active slot, not selected";
        }

        [BoxGroup("Inventory"), ShowInInspector, ShowIf(nameof(HasInventory))]
        [ValueDropdown(nameof(AvailableSlots))]
        [InfoBox("No active weapon. Check the starting weapons and enabled slots.", InfoMessageType.Warning, nameof(EmptyInventory))]
        [InfoBox("The active weapon has not received Select(). Its fire methods will return early.", InfoMessageType.Warning, nameof(SelectionMismatch))]
        private WeaponType ActiveSlot
        {
            get => Inventory?.ActiveSlot ?? default;
            set => Inventory?.TrySelectActiveSlot(value);
        }

        [BoxGroup("Inventory"), ShowInInspector, ReadOnly, ShowIf(nameof(HasInventory))]
        private string Hands => SlotStatus(WeaponType.Hands);

        [BoxGroup("Inventory"), ShowInInspector, ReadOnly, ShowIf(nameof(HasInventory))]
        private string Mop => SlotStatus(WeaponType.Mop);

        [BoxGroup("Inventory"), ShowInInspector, ReadOnly, ShowIf(nameof(HasInventory))]
        private string TrashBag => SlotStatus(WeaponType.TrashBag);

        [BoxGroup("Inventory"), ShowInInspector, ReadOnly, ShowIf(nameof(HasInventory))]
        private string WaterGun => SlotStatus(WeaponType.WaterGun);

        [BoxGroup("Inventory"), ShowInInspector, ReadOnly, ShowIf(nameof(HasInventory))]
        private string Special => SlotStatus(WeaponType.Special);

        // Look up weapon components on each read so switching slots cannot leave stale values.
        private T Part<T>() where T : class
        {
            var weapon = Weapon;
            return weapon != null && weapon.TryGet<T>(out var part) ? part : null;
        }

        private bool HasDurability => Part<HealthComponent>() != null;
        private bool HasDamage => Part<DamageComponent>() != null;
        private bool HasCooldown => Part<CooldownComponent>() != null;
        private bool HasBrush => Part<BrushComponent>() != null;
        private bool HasCleanliness => Part<CleanlinessComponent>() != null;
        private bool HasAmmo => Part<AmmoComponent>() != null;

        [BoxGroup("Active weapon"), ShowInInspector, ReadOnly, ShowIf(nameof(HasWeapon))]
        private string Owner => Part<OwnerComponent>()?.Owner?.Name ?? "Unassigned";

        [BoxGroup("Active weapon"), ShowInInspector, DelayedProperty, ShowIf(nameof(HasDurability))]
        private int Durability
        {
            get => Part<HealthComponent>()?.Current ?? 0;
            set => Part<HealthComponent>()?.SetCurrentForDebug(value);
        }

        [BoxGroup("Active weapon"), ShowInInspector, ReadOnly, ShowIf(nameof(HasDurability))]
        private int MaxDurability => Part<HealthComponent>()?.Max ?? 0;

        [BoxGroup("Active weapon"), ShowInInspector, DelayedProperty, ShowIf(nameof(HasDamage))]
        private int Damage
        {
            get => Part<DamageComponent>()?.Damage ?? 0;
            set => Part<DamageComponent>()?.SetDamage(value);
        }

        [BoxGroup("Active weapon"), ShowInInspector, DelayedProperty, ShowIf(nameof(HasCooldown))]
        private float Cooldown
        {
            get => Part<CooldownComponent>()?.Duration ?? 0f;
            set => Part<CooldownComponent>()?.SetDuration(value);
        }

        [BoxGroup("Active weapon"), ShowInInspector, ReadOnly, ShowIf(nameof(HasCooldown))]
        private float Remaining => Part<CooldownComponent>()?.Remaining ?? 0f;

        [BoxGroup("Active weapon"), ShowInInspector, DelayedProperty, ShowIf(nameof(HasBrush))]
        private int BrushRadius
        {
            get => Part<BrushComponent>()?.Radius ?? 0;
            set => Part<BrushComponent>()?.SetRadius(value);
        }

        [BoxGroup("Active weapon"), ShowInInspector, ReadOnly, ShowIf(nameof(HasCleanliness))]
        private string Cleanliness => Part<CleanlinessComponent>() is { } c ? $"{c.Current} / {c.Max}" : "";

        [BoxGroup("Active weapon"), ShowInInspector, ReadOnly, ShowIf(nameof(HasAmmo))]
        private string Ammo => Part<AmmoComponent>() is { } a ? $"{a.Current} / {a.Max}" : "";

        [BoxGroup("Active weapon"), Button, ShowIf(nameof(HasCleanliness))]
        private void Wash() => Part<CleanlinessComponent>()?.Wash();

        [BoxGroup("Active weapon"), Button, ShowIf(nameof(HasAmmo))]
        private void Reload() => Part<AmmoComponent>()?.Reload();

        [BoxGroup("Active weapon"), Button, ShowIf(nameof(HasCooldown))]
        private void ResetCooldown() => Part<CooldownComponent>()?.Reset();
#endif
    }
}
