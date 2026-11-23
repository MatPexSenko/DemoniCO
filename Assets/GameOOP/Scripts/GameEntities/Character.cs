using UnityEngine;

namespace Game
{
    public class Character : MonoBehaviour
    {
        [SerializeField]
        private CharacterMotor _motor;
        
        [SerializeField]
        private DetectInteractibleRaycastComponent _detect;
        
        
    }
}