using Game.WeaponEntities;

namespace Game.GameEntities
{
    public sealed class WashComponent
    {
        private readonly ResourceComponent _water;
        private readonly SpillComponent _spill;

        public WashComponent(ResourceComponent water, SpillComponent spill)
        {
            _water = water;
            _spill = spill;
        }

        public bool TryWash()
        {
            // Input may arrive after the bucket tilted but before the next physics tick.
            _spill.CheckTilt();
            return _water.TrySpend();
        }
    }
}
