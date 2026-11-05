using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [TestCase(SlotType.Head, ExpectedResult = false)]
        [TestCase(SlotType.Body, ExpectedResult = false)]
        [TestCase(SlotType.Legs, ExpectedResult = true)]
        [TestCase(SlotType.Hands, ExpectedResult = true)]
        public bool IsOccupied(SlotType slotType)
        {
            //Arrange:
            var sword = new object();
            var boots = new object();
            
            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            return equpment.IsOccupied(slotType);
        }
    }
}