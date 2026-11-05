using Atomic.Elements;
using Atomic.Entities;
using Game;
using UnityEngine;

public partial class CharacterInstaller : GameEntityInstaller
{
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
    private DetectInteractibleRaycastInstaller _raycastInstaller;

    [SerializeField] private ReactiveVariable<float> _stamina;

    public override void Install(IGameEntity entity)
    {
        entity.AddCharacterTag();
        _transformInstaller.Install(entity);
        
        entity.AddTrigger(_triggerEvents);
        
        entity.AddRotateDirection(_rotation);
        
        entity.AddBehaviour<RotateBehavior>();
        
        entity.AddStamina(_stamina);
        
        _healthInstaller.Install(entity);
        _characterControllerInstaller.Install(entity);
        _gravityInstaller.Install(entity);
        _characterMoveInstaller.Install(entity);
        _characterJumpInstaller.Install(entity);
        _crouchInstaller.Install(entity);
        _raycastInstaller.Install(entity);
        _pushInstaller.Install(entity);
        
        entity.AddDragItem(new Variable<IGameEntity>());
        entity.AddDragPosition(new Variable<Transform>(_dragTransform));
        
        
        entity.AddWeapon(new ReactiveVariable<IWeaponEntity>(_weapon));
    }
}
