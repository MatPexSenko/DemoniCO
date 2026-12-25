using System.Collections.Generic;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class BrushComponent
    {
        private readonly Texture2D _texture;

        private readonly List<CleanSample> _samples = new();

        public int Radius { get; private set; }

        public bool IsValid =>
            _texture != null &&
            _texture.isReadable &&
            Radius > 0;

        public BrushComponent(Texture2D texture, int radius)
        {
            _texture = texture;
            Radius = Mathf.Max(1, radius);
        }

        public void SetRadius(int radius)
        {
            Radius = Mathf.Max(1, radius);
        }

        public IReadOnlyList<CleanSample> BuildSamples(
            Vector2 hitUv,
            Vector2Int maskSize)
        {
            _samples.Clear();

            if (!IsValid || maskSize.x <= 0 || maskSize.y <= 0)
                return _samples;

            int diameter = Radius * 2;

            int startX =
                Mathf.FloorToInt(hitUv.x * maskSize.x) - Radius;

            int startY =
                Mathf.FloorToInt(hitUv.y * maskSize.y) - Radius;

            int minX = Mathf.Max(0, startX);
            int minY = Mathf.Max(0, startY);

            int maxX = Mathf.Min(maskSize.x, startX + diameter);
            int maxY = Mathf.Min(maskSize.y, startY + diameter);

            for (int y = minY; y < maxY; y++)
            {
                for (int x = minX; x < maxX; x++)
                {
                    float brushU =
                        (x - startX + 0.5f) / diameter;

                    float brushV =
                        (y - startY + 0.5f) / diameter;

                    float strength =
                        1f - _texture.GetPixelBilinear(
                            brushU, brushV).g;

                    if (strength <= 0f)
                        continue;

                    var pixelUv = new Vector2(
                        (x + 0.5f) / maskSize.x,
                        (y + 0.5f) / maskSize.y);

                    _samples.Add(
                        new CleanSample(pixelUv, strength));
                }
            }

            var textureSize = new Vector2(
                maskSize.x,
                maskSize.y);

            _samples.Sort((a, b) =>
            {
                Vector2 offsetA =
                    Vector2.Scale(a.Uv - hitUv, textureSize);

                Vector2 offsetB =
                    Vector2.Scale(b.Uv - hitUv, textureSize);

                return offsetA.sqrMagnitude
                    .CompareTo(offsetB.sqrMagnitude);
            });

            return _samples;
        }
    }
}