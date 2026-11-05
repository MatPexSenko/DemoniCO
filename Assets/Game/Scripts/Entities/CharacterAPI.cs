// using Atomic.Elements;
// using Atomic.Entities;
// using Game;
// using UnityEngine;
//
// [EntityExtensionsAPI]
// public static partial class CharacterAPI
// {
//     public static readonly TagKey<IEntity> Character = new(nameof(Character));
//     
//     public static readonly ValueKey<IEntity, IVariable<Vector3>> Position = new(nameof(Position));
//     public static readonly ValueKey<IEntity, IVariable<Quaternion>> Rotation = new(nameof(Rotation));
//     
//     
//     public static readonly ValueKey<IEntity, Quaternion> RotateDirection = new(nameof(RotateDirection));
//     
//     //Health
//     public static readonly TagKey<IEntity> Damageable = new(nameof(Damageable));
//     public static readonly ValueKey<IEntity, ReactiveVariable<int>> Health = new(nameof(Health));
//     
//     //Stamina
//     public static readonly ValueKey<IEntity, ReactiveVariable<float>> Stamina = new(nameof(Stamina));
//     
//     //Movement
//     public static readonly ValueKey<IEntity, IRequest<Vector3>> MoveRequest = new(nameof(MoveRequest));
//     public static readonly ValueKey<IEntity, IExpression<Vector3,bool>> MoveCondition = new(nameof(MoveCondition));
//     public static readonly ValueKey<IEntity, ICompositeAction<Vector3, float>> MoveAction = new(nameof(MoveAction));
//     public static readonly ValueKey<IEntity, IEvent<Vector3>> MoveEvent = new(nameof(MoveEvent));
//     public static readonly ValueKey<IEntity, CharacterController> CharacterController = new(nameof(CharacterController));
//     
//     //Gravity&Jump
//     public static readonly ValueKey<IEntity, IVariable<float>> VerticalSpeed = new(nameof(VerticalSpeed));
//     public static readonly ValueKey<IEntity, IRequest> JumpRequest = new(nameof(JumpRequest));
//     public static readonly ValueKey<IEntity, IExpression<bool>> JumpCondition = new(nameof(JumpCondition));
//     public static readonly ValueKey<IEntity, ICompositeAction<float>> JumpAction = new(nameof(JumpAction));
//     
//     //Crouch
//     public static readonly ValueKey<IEntity, IVariable<bool>> IsCrouch = new(nameof(IsCrouch));
//     public static readonly ValueKey<IEntity, IRequest> CrouchRequest = new(nameof(CrouchRequest));
//     public static readonly ValueKey<IEntity, IExpression<bool>> CrouchCondition = new(nameof(CrouchCondition));
//     public static readonly ValueKey<IEntity, ICompositeAction<bool>> CrouchAction = new(nameof(CrouchAction));
//
//     
//     public static readonly TagKey<IEntity> Moveable = new(nameof(Moveable));
//
//     public static readonly ValueKey<IEntity, ReactiveVariable<float>> MoveSpeed = new(nameof(MoveSpeed));
//     
//     public static readonly ValueKey<IEntity, Vector3> MoveDirection = new(nameof(MoveDirection));
//     
//     //Interact
//     public static readonly TagKey<IGameEntity> Interactible = new(nameof(Interactible));
//     
//     public static readonly ValueKey<IGameEntity, TriggerEvents> Trigger = new(nameof(Trigger));
//     
//     public static readonly ValueKey<IGameEntity, IGameEntity> Interactor = new(nameof(Interactor));
//     public static readonly ValueKey<IGameEntity, IExpression<IGameEntity,bool>> InteractCondition = new(nameof(InteractCondition));
//     public static readonly ValueKey<IGameEntity, ICompositeAction<IGameEntity>> InteractAction = new(nameof(InteractAction));
//     public static readonly ValueKey<IGameEntity, IEvent<IGameEntity>> InteractEvent = new(nameof(InteractEvent));
//     
//     public static readonly ValueKey<IGameEntity, IVariable<IEntity>> TargetInteractible = new(nameof(TargetInteractible));
//     
//     //Drag
//     public static readonly TagKey<IEntity> Draggable = new(nameof(Draggable));
//     public static readonly ValueKey<IEntity, IVariable<Transform>>DragPosition = new(nameof(DragPosition));
//     public static readonly ValueKey<IVariable<IEntity>> DragItem = new(nameof(DragItem));
//     
//     //Physics
//     public static readonly ValueKey<IEntity, Rigidbody> RigidBody = new(nameof(RigidBody));
//     
//     
//     
//     //CleaningTools&Guns
//     public static readonly ValueKey<IEntity, IVariable<Texture2D>> BrushTexture = new(nameof(BrushTexture));
// }