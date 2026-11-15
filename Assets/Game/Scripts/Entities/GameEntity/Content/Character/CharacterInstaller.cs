using Atomic.Elements;
using Atomic.Entities;
using Game;
using UnityEngine;

public partial class CharacterInstaller : GameEntityInstaller
{
    [Header("Начальные пушки")] 
    [SerializeField]
    private WeaponEntity _mopEntity, _trashBagEntity, _handsEntity;
    
    [Header("=======================")]
    [SerializeField]
    private TransformInstaller _transformInstaller;
    
    [SerializeField]
    private HealthInstaller _healthInstaller;
    
    [SerializeField]
    private Quaternion _rotation;
    
    [SerializeField]
    private CharacterMoveInstaller _characterMoveInstaller;
    
    [SerializeField]
    private CharacterJumpInstaller _characterJumpInstaller;
    
    [SerializeField]
    private CharacterControllerInstaller _characterControllerInstaller;

    [SerializeField] 
    private WeaponEntity _weapon;
    
    [SerializeField]
    private CrouchInstaller _crouchInstaller;
    
    [SerializeField]
    private GravityInstaller _gravityInstaller;
    
    [SerializeField]
    private PushInstaller _pushInstaller;
    
    
    [SerializeField]
    private TriggerEvents _triggerEvents;

    [SerializeField] 
    private Transform _dragTransform;
    
    [SerializeField]
    private DetectDragableRaycastInstaller _dragableRaycastInstaller;
    
    [SerializeField]
    private DetectInteractibleRaycastInstaller _raycastInstaller;
    
    [SerializeField]
    private StaminaInstaller _staminaInstaller;

    public override void Install(IGameEntity entity)
    {
        entity.AddCharacterTag();
        _transformInstaller.Install(entity);
        
        entity.AddTrigger(_triggerEvents);
        
        entity.AddRotateDirection(_rotation);
        
        entity.AddBehaviour<RotateBehavior>();
        
        _healthInstaller.Install(entity);
        _characterControllerInstaller.Install(entity);
        _gravityInstaller.Install(entity);
        _characterMoveInstaller.Install(entity);
        _characterJumpInstaller.Install(entity);
        _crouchInstaller.Install(entity);
        _raycastInstaller.Install(entity);
        _pushInstaller.Install(entity);
        _dragableRaycastInstaller.Install(entity);
        _staminaInstaller.Install(entity);
        
        entity.AddDragItem(new Variable<IGameEntity>());
        entity.AddDragPosition(new TransformPositionVariable(_dragTransform));
        entity.AddDragRotation(new TransformRotationVariable(_dragTransform));
        
        
        entity.AddWeapon(new ReactiveVariable<IWeaponEntity>(_weapon));
        
        
        entity.AddMopSlot(new Variable<IWeaponEntity>(_mopEntity));
        entity.AddTrashBagSlot(new Variable<IWeaponEntity>(_trashBagEntity));
        entity.AddHandsSlot(new Variable<IWeaponEntity>(_handsEntity));
        
        entity.AddActiveSlot(new ReactiveVariable<IWeaponEntity>( _handsEntity));
    }
}
