using System;
using UnityEngine;

namespace Game.GameEntities
{
    public sealed class FragileComponent
    {
        public bool IsBroken { get; private set; }
        public event Action<Vector3, Vector3> OnBroken;

        public void Break(Vector3 point, Vector3 normal)
        {
            if (IsBroken) return;
            IsBroken = true;
            OnBroken?.Invoke(point, normal);
        }
    }
}
