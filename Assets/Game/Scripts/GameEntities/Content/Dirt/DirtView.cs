using UnityEngine;
using UnityEngine.Rendering.Universal;
using Game.GameEntities;
using Zenject;

namespace Game
{
    public class DirtView : MonoBehaviour
    {
        [SerializeField] private Texture2D _dirtTexture;
        [SerializeField] private Material _dirtMaskMaterial;
        [SerializeField] private DecalProjector _decalProjector;
        private Material _material;

        [Inject]
        private void Construct(DirtMaskComponent mask)
        {
            _material = new Material(_dirtMaskMaterial);
            _material.SetTexture("_Mask", mask.Mask);
            _material.SetTexture("_DirtTexture", _dirtTexture);
            _decalProjector.material = _material;
        }

        private void OnDestroy()
        {
            if (_material) Destroy(_material);
        }
    }
}
