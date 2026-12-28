using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.GameEntities
{
    public sealed class DirtMaskComponent : IDisposable
    {
        public Texture2D Mask { get; }
        public Vector2Int MaskSize => new(Mask.width, Mask.height);
        public long InitialDirt { get; }
        public long CurrentDirt { get; private set; }

        public DirtMaskComponent(Texture2D shape)
        {
            var pixels = shape.GetPixels32();
            Mask = new Texture2D(shape.width, shape.height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp
            };
            Mask.SetPixels32(pixels);
            Mask.Apply();

            // The decal shader uses mask alpha for opacity, including partially cleaned pixels.
            foreach (var pixel in pixels)
                CurrentDirt += pixel.a;
            InitialDirt = CurrentDirt;
        }

        internal int Clean(IReadOnlyList<CleanSample> samples, int budget)
        {
            int spent = 0;
            foreach (var sample in samples)
            {
                if (spent >= budget) break;

                int x = Mathf.FloorToInt(sample.Uv.x * Mask.width);
                int y = Mathf.FloorToInt(sample.Uv.y * Mask.height);
                if (x < 0 || x >= Mask.width || y < 0 || y >= Mask.height)
                    continue;

                Color32 before = Mask.GetPixel(x, y);
                float keep = 1f - Mathf.Clamp01(sample.Strength);
                var after = new Color32(0, (byte)Mathf.RoundToInt(before.g * keep),
                    0, (byte)Mathf.RoundToInt(before.a * keep));
                if (after.a >= before.a) continue;

                Mask.SetPixel(x, y, after);
                CurrentDirt -= before.a - after.a;
                spent++;
            }

            if (spent > 0) Mask.Apply();
            return spent;
        }

        public void Dispose() => UnityEngine.Object.Destroy(Mask);
    }
}
