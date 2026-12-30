using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class BrushComponent
    {
        private readonly Texture2D _texture;
        private readonly List<RankedPixel> _ranked = new();
        private static readonly Comparison<RankedPixel> ByDistance =
            (a, b) => a.Distance.CompareTo(b.Distance);

        private struct RankedPixel
        {
            public BrushPixel Pixel;
            public float Distance;
        }

        public int Radius { get; private set; }
        public bool IsValid => _texture != null && _texture.isReadable && Radius > 0;

        public BrushComponent(Texture2D texture, int radius)
        {
            _texture = texture;
            SetRadius(radius);
        }

        public void SetRadius(int radius) => Radius = Mathf.Max(1, radius);

        // Only a nearly empty mop needs center-first order. Preserve the float UV
        // rounding and List.Sort tie order of the original CleanSample implementation.
        internal void OrderLimitedStamp(NativeList<BrushPixel> stamp, NativeList<BrushPixel> ordered,
            Vector2 uv, Vector2Int size, Vector2Int center)
        {
            _ranked.Clear();
            if (_ranked.Capacity < stamp.Length) _ranked.Capacity = stamp.Length;
            for (int i = 0; i < stamp.Length; i++)
            {
                var point = stamp[i];
                int x = center.x + point.X, y = center.y + point.Y;
                if ((uint)x >= (uint)size.x || (uint)y >= (uint)size.y) continue;

                var pixelUV = new Vector2((x + 0.5f) / size.x, (y + 0.5f) / size.y);
                var delta = Vector2.Scale(pixelUV - uv, size);
                _ranked.Add(new RankedPixel { Pixel = point, Distance = delta.sqrMagnitude });
            }
            _ranked.Sort(ByDistance);
            ordered.ResizeUninitialized(_ranked.Count);
            for (int i = 0; i < _ranked.Count; i++) ordered[i] = _ranked[i].Pixel;
        }

        internal void BuildStamp(NativeList<BrushPixel> stamp)
        {
            stamp.Clear();
            if (!IsValid) return;

            int diameter = checked(Radius * 2);
            int capacity = checked(diameter * diameter);
            if (stamp.Capacity < capacity) stamp.Capacity = capacity;
            for (int y = 0; y < diameter; y++)
            for (int x = 0; x < diameter; x++)
            {
                float u = (x + 0.5f) / diameter;
                float v = (y + 0.5f) / diameter;
                float strength = 1f - _texture.GetPixelBilinear(u, v).g;
                if (strength <= 0f) continue;
                stamp.AddNoResize(new BrushPixel
                {
                    X = x - Radius, Y = y - Radius, Keep = 1f - Mathf.Clamp01(strength)
                });
            }
        }
    }
}
