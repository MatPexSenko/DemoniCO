using System.Collections.Generic;
using Game.WeaponEntities;
using Game.GameEntities;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Game
{
    public sealed class Mop : WeaponTool
    {
        [ShowInInspector]
        private int _currentHealth;
        public override WeaponType Slot => WeaponType.Mop;
        public int CurrentHealth => _currentHealth;
        
        [SerializeField]
        private WeaponScriptableObject scriptableObject;
        
        [SerializeField] private Texture2D _mopBrushTexture;
        [SerializeField, Min(0f)] private float _mopCleanDistance = 5f;
        [SerializeField, Min(1)] private int _mopBrushRadiusPixels = 32;
        [SerializeField, Min(0)] private int _mopMaxHealth = 100_000;

        protected  void Awake()
        {
            _currentHealth = _mopMaxHealth;
        }
        protected override void OnOwnerChanged(bool firstOwner)
        {
            int capacity = Mathf.Max(0, _mopMaxHealth);
            _currentHealth = firstOwner ? capacity : Mathf.Min(_currentHealth, capacity);
        }

        public override void Use()
        {
            // if (!isActiveAndEnabled || Owner == null || _currentHealth <= 0)
            //     return;

            Transform origin = Camera.main.transform;
            Texture2D brushTexture = _mopBrushTexture;
            int brushRadiusPixels = _mopBrushRadiusPixels;
            if (origin == null || brushRadiusPixels <= 0 || brushTexture == null || !brushTexture.isReadable)
                return;

            var hits = Physics.RaycastAll(
                origin.position,
                origin.forward,
                _mopCleanDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            
            if (hits.Length <= 0)
                return;

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            if (hits[0].collider.TryGetComponent<Bucket>(out var bucket))
            {
                bucket.CleanMop(this);
                Debug.Log("Bucket cleared");
                return;
            }

            foreach (var hit in hits)
            {
                if (_currentHealth <= 0)
                    break;

                if (hit.collider is MeshCollider mesh && TryGetDirt(mesh, out var dirt))
                {
                    var samples = BuildSamples(hit.textureCoord, dirt.MaskSize, brushTexture, brushRadiusPixels);
                    _currentHealth -= dirt.Clean(samples, _currentHealth);
                }
            }
        }

        private static List<CleanSample> BuildSamples(Vector2 hitUv, Vector2Int maskSize,
            Texture2D brushTexture, int radiusPixels)
        {
            var samples = new List<CleanSample>();
            int diameter = radiusPixels * 2;
            int startX = Mathf.FloorToInt(hitUv.x * maskSize.x) - radiusPixels;
            int startY = Mathf.FloorToInt(hitUv.y * maskSize.y) - radiusPixels;
            int minX = Mathf.Max(0, startX);
            int minY = Mathf.Max(0, startY);
            int maxX = Mathf.Min(maskSize.x, startX + diameter);
            int maxY = Mathf.Min(maskSize.y, startY + diameter);

            for (int y = minY; y < maxY; y++)
            {
                for (int x = minX; x < maxX; x++)
                {
                    float brushU = (x - startX + 0.5f) / diameter;
                    float brushV = (y - startY + 0.5f) / diameter;
                    float strength = 1f - brushTexture.GetPixelBilinear(brushU, brushV).g;
                    if (strength <= 0f)
                        continue;

                    var pixelUv = new Vector2((x + 0.5f) / maskSize.x, (y + 0.5f) / maskSize.y);
                    samples.Add(new CleanSample(pixelUv, strength));
                }
            }

            var textureSize = new Vector2(maskSize.x, maskSize.y);
            samples.Sort((a, b) =>
            {
                Vector2 offsetA = Vector2.Scale(a.Uv - hitUv, textureSize);
                Vector2 offsetB = Vector2.Scale(b.Uv - hitUv, textureSize);
                return offsetA.sqrMagnitude.CompareTo(offsetB.sqrMagnitude);
            });

            return samples;
        }

        private static bool TryGetDirt(Collider mesh, out DirtComponent dirt)
        {
            var entity = mesh.GetComponentInParent<GameEntity>();
            dirt = null;
            return entity && entity.Initialized && entity.TryGet(out dirt) && !dirt.IsCleaned;
        }

        public override void Drop()
        {
            GameObject prefab = scriptableObject != null ? scriptableObject.ToolPickUpPrefab : null;
            if (prefab == null)
            {
                Debug.LogWarning("Assign a Tool Pick Up Prefab in the mop settings.", this);
                return;
            }

            var sceneContexts = ProjectContext.Instance.Container.Resolve<SceneContextRegistry>();
            var container = sceneContexts.TryGetContainerForScene(gameObject.scene);
            if (container == null)
            {
                Debug.LogWarning("No Zenject container was found for the mop scene.", this);
                return;
            }

            Debug.Log("Drop");
            container.InstantiatePrefab(prefab, Vector3.zero, Quaternion.identity, null);
        }
    }
}
