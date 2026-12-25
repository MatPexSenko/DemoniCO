using UnityEngine;
#if UNITY_EDITOR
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

        private bool IsReady
        {
            get
            {
                if (!Application.isPlaying)
                    return false;

                if (_entity == null)
                    _entity = GetComponent<GameEntity>();

                return _entity != null && _entity.Initialized && _entity.Container != null;
            }
        }

        [ShowInInspector, ReadOnly, HideIf(nameof(IsReady))]
        private string Status => Application.isPlaying
            ? "Waiting for GameEntity to initialize."
            : "Enter Play Mode to edit this entity.";

        private bool HasHealth => GetModel<HealthComponent>() != null;
        private bool HasTeam => GetModel<TeamComponent>() != null;
        private bool HasMovement => GetModel<CharacterMotor>() != null;
        private bool HasTransform => GetModel<TransformComponent>() != null;
        private bool HasTools => GetModel<WeaponInventoryComponent>() != null;
        private bool HasStats => Stats != null;
        private bool HasToolPrefab => GetModel<ToolPrefabComponent>() != null;

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasHealth)), BoxGroup(nameof(HasHealth) + "/Health")]
        private int CurrentHealth
        {
            get => GetModel<HealthComponent>()?.Current ?? 0;
            set => GetModel<HealthComponent>()?.SetCurrentForDebug(value);
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasHealth)), BoxGroup(nameof(HasHealth) + "/Health")]
        private int MaxHealth
        {
            get => GetModel<HealthComponent>()?.Max ?? 0;
            set => GetModel<HealthComponent>()?.SetMaxForDebug(value);
        }

        [ShowInInspector, ShowIfGroup(nameof(HasTeam)), BoxGroup(nameof(HasTeam) + "/Team")]
        private TeamType Team
        {
            get => GetModel<TeamComponent>()?.Team ?? default;
            set => GetModel<TeamComponent>()?.SetTeam(value);
        }

        [ShowInInspector, ShowIfGroup(nameof(HasMovement)), BoxGroup(nameof(HasMovement) + "/Movement")]
        private float Speed
        {
            get => GetModel<CharacterMotor>()?.Speed ?? 0f;
            set
            {
                if (GetModel<CharacterMotor>() is { } motor)
                    motor.Speed = value;
            }
        }

        [ShowInInspector, ShowIfGroup(nameof(HasTransform)), BoxGroup(nameof(HasTransform) + "/Transform")]
        private Vector3 Position
        {
            get => GetModel<TransformComponent>()?.Position ?? default;
            set
            {
                if (GetModel<TransformComponent>() is { } entityTransform)
                    entityTransform.Position = value;
            }
        }

        [ShowInInspector, ShowIfGroup(nameof(HasTransform)), BoxGroup(nameof(HasTransform) + "/Transform")]
        private Vector3 Rotation
        {
            get => GetModel<TransformComponent>()?.Rotation.eulerAngles ?? default;
            set
            {
                if (GetModel<TransformComponent>() is { } entityTransform)
                    entityTransform.Rotation = Quaternion.Euler(value);
            }
        }

        [ShowInInspector, ShowIfGroup(nameof(HasTools)), BoxGroup(nameof(HasTools) + "/Tools")]
        private WeaponType ActiveSlot
        {
            get => GetModel<WeaponInventoryComponent>()?.ActiveSlot ?? default;
            set => GetModel<WeaponInventoryComponent>()?.TrySelectActiveSlot(value);
        }

        [ShowInInspector, ReadOnly, ShowIfGroup(nameof(HasTools)), BoxGroup(nameof(HasTools) + "/Tools")]
        private WeaponTool ActiveTool => GetModel<WeaponInventoryComponent>()?.ActiveTool;

        private StatsComponent Stats => GetModel<StatsComponent>();

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int HealthStat
        {
            get => Stats?.Health ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Health = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Stamina
        {
            get => Stats?.Stamina ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Stamina = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Power
        {
            get => Stats?.Power ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Power = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Intelligence
        {
            get => Stats?.Intelegience ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Intelegience = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Agility
        {
            get => Stats?.Agility ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Agility = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Faith
        {
            get => Stats?.Faith ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Faith = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Radius
        {
            get => Stats?.Radius ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Radius = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Adaptive
        {
            get => Stats?.Adaptive ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Adaptive = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Armor
        {
            get => Stats?.Armor ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Armor = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int Lucky
        {
            get => Stats?.Lucky ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.Lucky = value;
            }
        }

        [ShowInInspector, DelayedProperty, ShowIfGroup(nameof(HasStats)), BoxGroup(nameof(HasStats) + "/Stats")]
        private int CharacterLevel
        {
            get => Stats?.CharacterLevel ?? 0;
            set
            {
                if (Stats is { } stats)
                    stats.CharacterLevel = value;
            }
        }

        // [ShowInInspector, AssetsOnly, ShowIfGroup(nameof(HasToolPrefab)), BoxGroup(nameof(HasToolPrefab) + "/Tool Pickup")]
        // private GameEntity ToolPrefab
        // {
        //     get => GetModel<ToolPrefabComponent>()?.GetToolPrefab();
        //     set => GetModel<ToolPrefabComponent>()?.SetToolPrefabForDebug(value);
        // }

        private T GetModel<T>() where T : class
        {
            if (!IsReady || !_entity.Container.HasBindingId(typeof(T), null, InjectSources.Local))
                return null;

            return _entity.TryGet<T>(out var component) ? component : null;
        }
#endif
    }
}

