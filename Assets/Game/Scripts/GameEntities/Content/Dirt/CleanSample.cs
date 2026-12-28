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
}
