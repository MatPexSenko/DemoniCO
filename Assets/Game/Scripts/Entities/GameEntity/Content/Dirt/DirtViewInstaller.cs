using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game
{
    public class DirtViewInstaller : GameEntityInstaller
    {
        [SerializeField] DecalProjector _decalProjector;
        
        public override void Install(IGameEntity entity)
        {
            _decalProjector.material = entity.GetDirtMaskMaterial().Value;
        }
    }
}