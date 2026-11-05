// using Atomic.Elements;
// using Atomic.Entities;
// using UnityEngine;
//
// namespace Game
// {
//     public class MopInstaller : MonoEntityInstaller
//     {
//         
//         [SerializeField]
//         private IVariable<Texture2D> _brushTexture;
//         
//         [SerializeField]
//         private Optional<MonoEntity> _pickUpPrefab;
//         public override void Install(IEntity entity)
//         {
//             entity.AddBrushTexture(_brushTexture);
//         }
//     }
// }