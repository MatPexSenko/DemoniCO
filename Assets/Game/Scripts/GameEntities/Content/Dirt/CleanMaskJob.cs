using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Game
{
    internal struct BrushPixel
    {
        public int X, Y;
        public float Keep;
    }

    internal struct CleanJobResult
    {
        public int Spent;
        public long RemovedAlpha;
    }

    [BurstCompile(FloatMode = FloatMode.Strict)]
    internal struct CleanMaskJob : IJob
    {
        [ReadOnly] public NativeArray<BrushPixel> Brush;
        public NativeArray<Color32> Pixels;
        [WriteOnly] public NativeArray<CleanJobResult> Result;
        public int Width, Height, Budget;
        public Vector2Int Center;

        public void Execute()
        {
            var result = new CleanJobResult();

            for (int i = 0; i < Brush.Length && result.Spent < Budget; i++)
            {
                var point = Brush[i];
                int x = Center.x + point.X, y = Center.y + point.Y;
                if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) continue;

                int index = y * Width + x;
                Erase(index, point.Keep, ref result);
            }
            Result[0] = result;
        }

        private void Erase(int index, float keep, ref CleanJobResult result)
        {
            Color32 before = Pixels[index];
            byte alpha = (byte)math.round(before.a * keep);
            if (alpha >= before.a) return;
            Pixels[index] = new Color32(0, (byte)math.round(before.g * keep), 0, alpha);
            result.RemovedAlpha += before.a - alpha;
            result.Spent++;
        }
    }
}
