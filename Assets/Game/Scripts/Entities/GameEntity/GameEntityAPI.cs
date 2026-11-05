using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [EntityExtensionsAPI]
    public static partial class GamEntityAPI
    {
        public static readonly TagKey<IGameEntity> Character = new(nameof(Character));
    
        public static readonly ValueKey<IGameEntity, IVariable<Vector3>> Position = new(nameof(Position));
        public static readonly ValueKey<IGameEntity, IVariable<Quaternion>> Rotation = new(nameof(Rotation));
        public static readonly ValueKey<IGameEntity, Quaternion> RotateDirection = new(nameof(RotateDirection));
        
        //Health
        public static readonly TagKey<IGameEntity> Damageable = new(nameof(Damageable));
        public static readonly ValueKey<IGameEntity, ReactiveVariable<int>> Health = new(nameof(Health));
        
        //Stamina
        public static readonly ValueKey<IGameEntity, ReactiveVariable<float>> Stamina = new(nameof(Stamina));
        
        //Movement
        
        public static readonly TagKey<IGameEntity> Moveable = new(nameof(Moveable));

        public static readonly ValueKey<IGameEntity, ReactiveVariable<float>> MoveSpeed = new(nameof(MoveSpeed));
        
        public static readonly ValueKey<IGameEntity, Vector3> MoveDirection = new(nameof(MoveDirection));
        
        public static readonly ValueKey<IGameEntity, IRequest<Vector3>> MoveRequest = new(nameof(MoveRequest));
        public static readonly ValueKey<IGameEntity, IExpression<Vector3,bool>> MoveCondition = new(nameof(MoveCondition));
        public static readonly ValueKey<IGameEntity, ICompositeAction<Vector3, float>> MoveAction = new(nameof(MoveAction));
        public static readonly ValueKey<IGameEntity, IEvent<Vector3>> MoveEvent = new(nameof(MoveEvent));
        public static readonly ValueKey<IGameEntity, CharacterController> CharacterController = new(nameof(CharacterController));
        
        //Gravity&Jump
        public static readonly ValueKey<IGameEntity, IVariable<float>> VerticalSpeed = new(nameof(VerticalSpeed));
        public static readonly ValueKey<IGameEntity, IRequest> JumpRequest = new(nameof(JumpRequest));
        public static readonly ValueKey<IGameEntity, IExpression<bool>> JumpCondition = new(nameof(JumpCondition));
        public static readonly ValueKey<IGameEntity, ICompositeAction<float>> JumpAction = new(nameof(JumpAction));
        
        //Crouch
        public static readonly ValueKey<IGameEntity, IVariable<bool>> IsCrouch = new(nameof(IsCrouch));
        public static readonly ValueKey<IGameEntity, IRequest> CrouchRequest = new(nameof(CrouchRequest));
        public static readonly ValueKey<IGameEntity, IExpression<bool>> CrouchCondition = new(nameof(CrouchCondition));
        public static readonly ValueKey<IGameEntity, ICompositeAction<bool>> CrouchAction = new(nameof(CrouchAction));

        
        
        
        //Interact
        public static readonly TagKey<IGameEntity> Interactible = new(nameof(Interactible));
        
        public static readonly ValueKey<IGameEntity, TriggerEvents> Trigger = new(nameof(Trigger));
        
        public static readonly ValueKey<IGameEntity, IGameEntity> Interactor = new(nameof(Interactor));
        public static readonly ValueKey<IGameEntity, IExpression<IGameEntity,bool>> InteractCondition = new(nameof(InteractCondition));
        public static readonly ValueKey<IGameEntity, ICompositeAction<IGameEntity>> InteractAction = new(nameof(InteractAction));
        public static readonly ValueKey<IGameEntity, IEvent<IGameEntity>> InteractEvent = new(nameof(InteractEvent));
        
        public static readonly ValueKey<IGameEntity, IVariable<IGameEntity>> TargetInteractible = new(nameof(TargetInteractible));
        
        //Drag
        public static readonly TagKey<IGameEntity> Draggable = new(nameof(Draggable));
        public static readonly ValueKey<IGameEntity, IVariable<Transform>>DragPosition = new(nameof(DragPosition));
        public static readonly ValueKey<IVariable<IGameEntity>> DragItem = new(nameof(DragItem));
        public static readonly ValueKey<IVariable<Vector3>> ThrowVelocity = new(nameof(ThrowVelocity));
        
        //Physics
        public static readonly ValueKey<IGameEntity, Rigidbody> RigidBody = new(nameof(RigidBody));
        
        //Weapons
        public static readonly ValueKey<IGameEntity, IReactiveVariable<IWeaponEntity>> Weapon = new(nameof(Weapon));
        public static readonly ValueKey<IGameEntity,WeaponEntity> WeaponPrefab = new(nameof(WeaponPrefab));
        
        }
}