using UnityEngine;

namespace Game
{
    public sealed class Switch : MonoBehaviour,  IInteractible
    {
        public void Interact()
        {
            Debug.Log("Switch Light");
        }
    }
}