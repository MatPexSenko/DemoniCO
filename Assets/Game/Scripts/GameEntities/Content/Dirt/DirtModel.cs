using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public readonly struct CleanSample
    {
        public readonly Vector2 Uv;
        public readonly float Strength;

        public CleanSample(Vector2 uv, float strength)
        {
            Uv = uv;
            Strength = strength;
        }
    }

    public class DirtModel : MonoBehaviour
    {
        private static readonly int MaskId = Shader.PropertyToID("_Mask");
        private static readonly int DirtTexId = Shader.PropertyToID("_DirtTexture"); // имя из твоего шейдера

        [SerializeField] private Texture2D dirtShape;    // форма грязи (источник маски)
        [SerializeField] private Texture2D dirtTexture;  // визуальная текстура грязи
        [SerializeField] private Material _dirtMaskMaterial;

        public Material MaterialInstance => _materialMaterialInstance;
        public Vector2Int MaskSize => _templateDirt != null
            ? new Vector2Int(_templateDirt.width, _templateDirt.height)
            : Vector2Int.zero;

        private Texture2D _templateDirt;
        private Material _materialMaterialInstance;


        private void Awake()
        {
            _materialMaterialInstance = CreateMaterial();
        }

        public void CleanSamples(IReadOnlyList<CleanSample> samples, ref int pixelBudget)
        {
            Texture2D mask = _templateDirt;
            if (mask == null || samples == null || pixelBudget <= 0)
                return;

            bool changed = false;
            foreach (var sample in samples)
            {
                if (pixelBudget <= 0)
                    break;

                int x = Mathf.FloorToInt(sample.Uv.x * mask.width);
                int y = Mathf.FloorToInt(sample.Uv.y * mask.height);
                if (x < 0 || x >= mask.width || y < 0 || y >= mask.height)
                    continue;

                Color32 before = mask.GetPixel(x, y);
                float keep = 1f - Mathf.Clamp01(sample.Strength);
                Color32 after = ApplyBrush(before, new Color(0f, keep, 0f, keep));
                if (after.g >= before.g && after.a >= before.a)
                    continue;

                mask.SetPixel(x, y, after);
                pixelBudget--;
                changed = true;
            }

            if (changed)
                mask.Apply();
        }

        /*
        public bool CleanTexture(Texture2D brush, Vector2 uv, ref int pixelBudget)
        {
            Texture2D mask = _templateDirt;
            if (mask == null || brush == null || !brush.isReadable)
                return false;

            int startX = (int)(uv.x * mask.width) - brush.width / 2;
            int startY = (int)(uv.y * mask.height) - brush.height / 2;

            int minX = Mathf.Max(startX, 0);
            int minY = Mathf.Max(startY, 0);
            int maxX = Mathf.Min(startX + brush.width, mask.width);
            int maxY = Mathf.Min(startY + brush.height, mask.height);
            if (minX >= maxX || minY >= maxY)
                return false;

            var p = 0;
            for (int y = minY; y < maxY; y++)
            {
                for (int x = minX; x < maxX; x++)
                {
                    Color brushPixel = brush.GetPixel(x - startX, y - startY);
                    Color dirtPixel = mask.GetPixel(x, y);
                    mask.SetPixel(x, y, ApplyBrush(dirtPixel, brushPixel));
                    pixelBudget--;
                    p++;
                }
            }

            mask.Apply();
            Debug.Log("Пикселей очищено: " + p);
            return true;
        }

        public void CleanSphere(MeshCollider surface, Vector3 center, float radius, Texture2D brush, ref int pixelBudget)
        {
            Texture2D mask = _templateDirt;
            Mesh mesh = surface.sharedMesh;
            bool useBrush = brush != null;
            if (mask == null || mesh == null || !mesh.isReadable || radius <= 0f ||
                pixelBudget <= 0 || (useBrush && !brush.isReadable))
                return;

            Vector3[] vertices = mesh.vertices;
            Vector2[] meshUvs = mesh.uv;
            int[] triangles = mesh.triangles;
            if (meshUvs.Length != vertices.Length)
                return;

            Transform surfaceTransform = surface.transform;
            float radiusSquared = radius * radius;

            for (int y = 0; y < mask.height && pixelBudget > 0; y++)
            {
                for (int x = 0; x < mask.width && pixelBudget > 0; x++)
                {
                    var uv = new Vector2((x + 0.5f) / mask.width, (y + 0.5f) / mask.height);
                    float pixelDistanceSquared = GetDistanceSquared(uv);
                    if (pixelDistanceSquared > radiusSquared)
                        continue;

                    Color32 dirtPixel = mask.GetPixel(x, y);
                    Color32 cleanedPixel = default;
                    if (useBrush)
                    {
                        // Read the radial mask from its transparent center toward the green edge.
                        float brushU = 0.5f + 0.5f * (Mathf.Sqrt(pixelDistanceSquared) / radius);
                        Color brushPixel = brush.GetPixelBilinear(brushU, 0.5f);
                        cleanedPixel = ApplyBrush(dirtPixel, brushPixel);
                    }

                    if (cleanedPixel.g >= dirtPixel.g && cleanedPixel.a >= dirtPixel.a)
                        continue;

                    mask.SetPixel(x, y, cleanedPixel);
                    pixelBudget--;
                }
            }

            mask.Apply();

            float GetDistanceSquared(Vector2 uv)
            {
                const float uvTolerance = 0.000001f;
                float nearestDistanceSquared = float.PositiveInfinity;

                for (int i = 0; i < triangles.Length; i += 3)
                {
                    int a = triangles[i];
                    int b = triangles[i + 1];
                    int c = triangles[i + 2];
                    Vector2 ab = meshUvs[b] - meshUvs[a];
                    Vector2 ac = meshUvs[c] - meshUvs[a];
                    Vector2 offset = uv - meshUvs[a];
                    float determinant = ab.x * ac.y - ab.y * ac.x;
                    if (Mathf.Approximately(determinant, 0f))
                        continue;

                    float weightB = (offset.x * ac.y - offset.y * ac.x) / determinant;
                    float weightC = (ab.x * offset.y - ab.y * offset.x) / determinant;
                    float weightA = 1f - weightB - weightC;
                    if (weightA < -uvTolerance || weightB < -uvTolerance || weightC < -uvTolerance)
                        continue;

                    Vector3 localPoint = vertices[a] * weightA + vertices[b] * weightB + vertices[c] * weightC;
                    Vector3 worldPoint = surfaceTransform.TransformPoint(localPoint);
                    nearestDistanceSquared = Mathf.Min(nearestDistanceSquared, (worldPoint - center).sqrMagnitude);
                }

                return nearestDistanceSquared;
            }
        }
        */

        private static Color ApplyBrush(Color dirtPixel, Color brushPixel)
        {
            return new Color(0f, dirtPixel.g * brushPixel.g, 0f, dirtPixel.a * brushPixel.a);
        }

        private Material CreateMaterial()
        {
            // Маска: копия формы, в которую можно рисовать
            _templateDirt = new Texture2D(dirtShape.width, dirtShape.height, TextureFormat.RGBA32, false);
            _templateDirt.SetPixels32(dirtShape.GetPixels32());
            _templateDirt.wrapMode = TextureWrapMode.Clamp;
            _templateDirt.Apply();

            _materialMaterialInstance = new Material(_dirtMaskMaterial);
            _materialMaterialInstance.SetTexture(MaskId, _templateDirt);
            _materialMaterialInstance.SetTexture(DirtTexId, dirtTexture); // сама текстура грязи

            return _materialMaterialInstance;
        }
    }
}