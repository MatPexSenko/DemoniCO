namespace Game.GameEntities
{
    public enum HandsInventorySlots
    {
        HandsSlop = 0,
        MopSlot = 1,
        TrashBagSlot = 2,
        WaterGunSlot = 3,
        SpecialSlot = 4
    }
    
    public sealed class HandsInventory
    {
        private HandsInventorySlots _handsActiveSlot;
        
        public HandsInventory()
        {
            
        }
        
        
    }
}