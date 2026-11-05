using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Modules
{
    public class DirtModel : MonoBehaviour
    {
        private static readonly int MaskId = Shader.PropertyToID("_Mask");

        [SerializeField]
        private Texture2D _dirtMask;

        [SerializeField]
        private Material _dirtMaskMat;

        [SerializeField]
        private Texture2D _brushMask;

        [SerializeField]
        private DecalProjector _decalProjector;

        private Texture2D _templateDirt;
        private Material _materialInstance;
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            CreateTexture();
        }

        private void OnDestroy()
        {
            if (_templateDirt != null) Destroy(_templateDirt);
            if (_materialInstance != null) Destroy(_materialInstance);
        }

        private void Update()
        {
            //if (!Input.GetMouseButton(0)) return;
            if (!Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hit)) return;
            if (hit.collider != _collider) return;

            Vector2 coord = hit.textureCoord;

            // центр кисти в точке попадания
            int startX = (int)(coord.x * _templateDirt.width) - _brushMask.width / 2;
            int startY = (int)(coord.y * _templateDirt.height) - _brushMask.height / 2;

            for (int y = 0; y < _brushMask.height; y++)
            {
                int ty = startY + y;
                if (ty < 0 || ty >= _templateDirt.height) continue;

                for (int x = 0; x < _brushMask.width; x++)
                {
                    int tx = startX + x;
                    if (tx < 0 || tx >= _templateDirt.width) continue;

                    Color brush = _brushMask.GetPixel(x, y);
                    Color dirt = _templateDirt.GetPixel(tx, ty);

                    _templateDirt.SetPixel(tx, ty,
                        new Color(0, dirt.g * brush.g, 0, brush.a * dirt.a));
                }
            }

            _templateDirt.Apply();
        }

        private void CreateTexture()
        {
            _templateDirt = new Texture2D(_dirtMask.width, _dirtMask.height);
            _templateDirt.SetPixels(_dirtMask.GetPixels());
            _templateDirt.wrapMode = TextureWrapMode.Clamp;
            _templateDirt.Apply();

            _materialInstance = new Material(_dirtMaskMat);
            _materialInstance.SetTexture(MaskId, _templateDirt);

            _decalProjector.material = _materialInstance;
        }
    }
}