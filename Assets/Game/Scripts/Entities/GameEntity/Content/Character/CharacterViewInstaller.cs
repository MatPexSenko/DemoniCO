using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class CharacterViewInstaller : GameEntityInstaller
    {
        private const string NAME_FORMAT = "Character ({0})";
        
        private static readonly int IsXMovingHash = Animator.StringToHash("x");
        private static readonly int IsZMovingHash = Animator.StringToHash("z");

        private static readonly int Death = Animator.StringToHash(nameof(Death));
        private static readonly int Fire = Animator.StringToHash(nameof(Fire));
        private static readonly int IsMoving = Animator.StringToHash(nameof(IsMoving));
        private static readonly int TakeDamage = Animator.StringToHash(nameof(TakeDamage));
        private static readonly int Health = Animator.StringToHash(nameof(Health));
        private static readonly int Respawn = Animator.StringToHash("Respawn");

        [SerializeField]
        private Animator _animator;
        
        [SerializeField]
        private Renderer _renderer;
        
        [SerializeField]
        private GameObject _weaponVisual;

        [SerializeField]
        private ParticleSystem _bloodVfx;
        
        [SerializeField]
        private GameObject _mop, _trashBag;

        [Header("Canvas")]
        [SerializeField]
        private Canvas _canvas;

        private readonly DisposableComposite _disposables = new();
        
        public override void Install(IGameEntity entity)
        {
            entity.GetMoveEvent().Subscribe(Vector =>
            {
                var dir = Quaternion.Inverse(entity.GetRotation().Value) * Vector;
                
                _animator.SetFloat(IsXMovingHash,dir.x);
                _animator.SetFloat(IsZMovingHash, dir.z);
            }).AddTo(_disposables);
            
            entity.GetActiveSlot().Observe(weapon => _weaponVisual.SetActive(weapon!= null)).AddTo(_disposables);
            entity.GetActiveSlot().Observe(weapon => SetWeapon(weapon)).AddTo(_disposables);
        }

        private void SetWeapon(IWeaponEntity weapon)
        {
            if (weapon==null)
                return;
            
            if (weapon.HasMopTag())
            {
                _mop.gameObject.SetActive(true);
                _trashBag.SetActive(false);
                return;
            }
            if (weapon.HasTrashBagTag())
            {
                _mop.gameObject.SetActive(false);
                _trashBag.SetActive(true);
                return;
            }
            _mop.gameObject.SetActive(false);
            _trashBag.SetActive(false);
        }
        
        public override void Uninstall(IGameEntity entity)
        {
            _disposables.Dispose();
        }
    }
}