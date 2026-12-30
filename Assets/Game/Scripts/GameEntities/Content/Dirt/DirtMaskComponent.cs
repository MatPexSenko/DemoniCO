using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace Game.GameEntities
{
    public sealed class DirtMaskComponent : IDisposable
    {
        public Texture2D Mask { get; }
        public Vector2Int MaskSize => new(Mask.width, Mask.height);
        public long InitialDirt { get; }
        public long CurrentDirt { get; private set; }
        internal bool IsDisposed { get; private set; }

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

        // A job can run until LateTick. Never retain a view into Unity's texture across callbacks.
        internal void CopyTo(NativeList<Color32> buffer)
        {
            var source = Mask.GetPixelData<Color32>(0);
            buffer.ResizeUninitialized(source.Length);
            buffer.AsArray().CopyFrom(source);
        }

        internal void Apply(NativeArray<Color32> pixels, long removedAlpha)
        {
            Mask.SetPixelData(pixels, 0);
            Mask.Apply(false, false);
            CurrentDirt -= removedAlpha;
        }

        internal int Clean(IReadOnlyList<CleanSample> samples, int budget)
        {
            var pixels = Mask.GetPixelData<Color32>(0);
            int width = Mask.width, height = Mask.height;
            int spent = 0;
            for (int i = 0; i < samples.Count && spent < budget; i++)
            {
                var sample = samples[i];
                int x = Mathf.FloorToInt(sample.Uv.x * width);
                int y = Mathf.FloorToInt(sample.Uv.y * height);
                if (x < 0 || x >= width || y < 0 || y >= height)
                    continue;

                int index = y * width + x;
                Color32 before = pixels[index];
                float keep = 1f - Mathf.Clamp01(sample.Strength);
                var after = new Color32(0, (byte)Mathf.RoundToInt(before.g * keep),
                    0, (byte)Mathf.RoundToInt(before.a * keep));
                if (after.a >= before.a) continue;

                pixels[index] = after;
                CurrentDirt -= before.a - after.a;
                spent++;
            }

            if (spent > 0) Mask.Apply(false, false);
            return spent;
        }

        public void Dispose()
        {
            IsDisposed = true;
            UnityEngine.Object.Destroy(Mask);
        }
    }
}
