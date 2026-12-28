using Modules.AI;
using UnityEngine;

namespace Game.AI
{
    [BlackboardAPI]
    public static class EnemyBlackboard
    {
        public static readonly BlackboardValueKey<Vector3> WanderOrigin = new(nameof(WanderOrigin));
        public static readonly BlackboardValueKey<Vector3> MoveTarget = new(nameof(MoveTarget));
        public static readonly BlackboardTagKey IsWaiting = new(nameof(IsWaiting));
    }
}
