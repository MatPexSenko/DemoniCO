using UnityEngine;

namespace Game.WeaponEntities
{
    public sealed class CooldownComponent
    {
        private float _nextUseTime;
    
        public float Duration { get; private set; }
    
        public bool IsReady => Time.time >= _nextUseTime;
    
        public float Remaining =>
            Mathf.Max(0f, _nextUseTime - Time.time);
    
        public CooldownComponent(float duration)
        {
            Duration = Mathf.Max(0f, duration);
        }
    
        public void Start()
        {
            _nextUseTime = Time.time + Duration;
        }
    
        public void Reset()
        {
            _nextUseTime = 0f;
        }
    
        public void SetDuration(float duration)
        {
            Duration = Mathf.Max(0f, duration);
        }
    }
}