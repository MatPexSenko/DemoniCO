using UnityEngine;

namespace Game
{
    [RequireComponent(typeof(Rigidbody))]
    public class Bucket : MonoBehaviour, IDraggable
    {
        public int UseCount = 3;

        public Rigidbody DragBody { get; private set; }

        private void Awake()
        {
            DragBody = GetComponent<Rigidbody>();
        }

        public void CleanMop(Mop mop)
        {
            if (UseCount > 0)
            {
                //mop.Clean();
                UseCount--;
            }
        }
    }
}