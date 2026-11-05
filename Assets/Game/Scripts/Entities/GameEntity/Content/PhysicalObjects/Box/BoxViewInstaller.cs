using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class BoxViewInstaller : GameEntityInstaller
    {
        [SerializeField]
        private Renderer _renderer;
        //
        // private readonly DisposableComposite _disposables = new();
        
        public override void Install(IGameEntity entity)
        {

        }
        
        // public override void Uninstall(IGameEntity entity)
        // {
        //     _disposables.Dispose();
        // }
    }
}