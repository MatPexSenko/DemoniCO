namespace Game.GameEntities
{
    public sealed class ToolPrefabComponent
    {
        private WeaponTool _toolPrefab;
        public ToolPrefabComponent(WeaponTool ToolPrefab)
        {
            _toolPrefab = ToolPrefab;
        }

        public WeaponTool GetToolPrefab()
        {
            return _toolPrefab;
        }

#if UNITY_EDITOR
        internal void SetToolPrefabForDebug(WeaponTool toolPrefab)
        {
            _toolPrefab = toolPrefab;
        }
#endif
    }
}