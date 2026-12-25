using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game
{
    public class DirtView : MonoBehaviour
    {
        [SerializeField]
        private DirtModel _dirtModel;
        
        [SerializeField]
        private DecalProjector _decalProjector;

        private void Start()
        {
            _decalProjector.material = _dirtModel.MaterialInstance;
        }
    }
}