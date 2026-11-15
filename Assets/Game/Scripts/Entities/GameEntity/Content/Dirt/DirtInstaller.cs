using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class DirtInstaller : GameEntityInstaller
    {
        private static readonly int MaskId = Shader.PropertyToID("_Mask");
        private static readonly int DirtTexId = Shader.PropertyToID("_DirtTexture"); // имя из твоего шейдера

        [SerializeField] private Texture2D dirtShape;    // форма грязи (источник маски)
        [SerializeField] private Texture2D dirtTexture;  // визуальная текстура грязи
        [SerializeField] private Material _dirtMaskMaterial;

        private Texture2D _templateDirt;
        private Material _materialInstance;

        public override void Install(IGameEntity entity)
        {
            entity.AddCleanableTag();

            entity.AddDirtMaskMaterial(new Const<Material>(CreateMaterial()));
            entity.AddDirtMask(new Variable<Texture2D>(_templateDirt));

            entity.AddCleanCommand(new Command<IWeaponEntity, Vector2>());

            entity.GetCleanCommand()
                .AddCondition((target, _) => target.GetIsClean().Value)
                .AddAction((weapon, uv) => entity.CleanTexture(weapon.GetBrush(), uv));
        }

        private Material CreateMaterial()
        {
            // Маска: копия формы, в которую можно рисовать
            _templateDirt = new Texture2D(dirtShape.width, dirtShape.height, TextureFormat.RGBA32, false);
            _templateDirt.SetPixels32(dirtShape.GetPixels32());
            _templateDirt.wrapMode = TextureWrapMode.Clamp;
            _templateDirt.Apply();

            _materialInstance = new Material(_dirtMaskMaterial);
            _materialInstance.SetTexture(MaskId, _templateDirt);
            _materialInstance.SetTexture(DirtTexId, dirtTexture); // сама текстура грязи

            return _materialInstance;
        }
    }
}