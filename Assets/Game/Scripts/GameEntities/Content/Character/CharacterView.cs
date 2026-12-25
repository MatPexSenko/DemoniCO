using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    // public sealed class CharacterView : MonoBehaviour
    // {
    //     private static readonly int IsMoving = Animator.StringToHash(nameof(IsMoving));
    //     private static readonly int Death = Animator.StringToHash(nameof(Death));
    //     private static readonly int Fire = Animator.StringToHash(nameof(Fire));
    //
    //     [SerializeField]
    //     private GameEntity _character;
    //
    //     [SerializeField]
    //     private Animator _animator;
    //
    //     [SerializeField]
    //     private Renderer _renderer;
    //
    //     [Inject]
    //     private TeamCatalog _catalog;
    //
    //     [SerializeField]
    //     private float _moveThreshold = 0.05f;
    //
    //     private float _moveTime;
    //
    //     private void OnEnable()
    //     {
    //         _character.Get<MoveComponent>().OnMoved += this.OnMoved;
    //         _character.Get<FireComponent>().OnFire += this.OnFire;
    //         _character.Get<HealthComponent>().OnDeath += this.OnDeath;
    //         _character.Get<TeamComponent>().OnTeamChanged += this.OnTeamChanged;
    //         this.OnTeamChanged(_character.Get<TeamComponent>().Team);
    //     }
    //     
    //     private void OnDisable()
    //     {
    //         _character.Get<MoveComponent>().OnMoved -= this.OnMoved;
    //         _character.Get<FireComponent>().OnFire -= this.OnFire;
    //         _character.Get<HealthComponent>().OnDeath -= this.OnDeath;
    //         _character.Get<TeamComponent>().OnTeamChanged -= this.OnTeamChanged;
    //     }
    //
    //     private void LateUpdate()
    //     {
    //         if (_moveTime > 0 && Time.time - _moveTime > _moveThreshold)
    //         {
    //             _animator.SetBool(IsMoving, false);
    //             _moveTime = 0;
    //         }
    //     }
    //
    //     private void OnTeamChanged(TeamType team)
    //     {
    //         if (_catalog.TryGetTeam(team, out TeamConfig config)) 
    //             _renderer.material = config.Material;
    //     }
    //     
    //     private void OnMoved(Vector3 _)
    //     {
    //         _animator.SetBool(IsMoving, true);
    //         _moveTime = Time.time;
    //     }
    //
    //     private void OnDeath()
    //     {
    //         _animator.SetTrigger(Death);
    //     }
    //
    //     private void OnFire()
    //     {
    //         _animator.SetTrigger(Fire);
    //     }
    // }
}