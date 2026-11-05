using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [TestCase(SlotType.Head, ExpectedResult = true)]
        [TestCase(SlotType.Body, ExpectedResult = true)]
        [TestCase(SlotType.Legs, ExpectedResult = false)]
        [TestCase(SlotType.Hands, ExpectedResult = false)]
        public bool IsFree(SlotType slotType)
        {
            //Arrange:
            var sword = new object();
            var boots = new object();
            
            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            return equpment.IsFree(slotType);
        }
    }
}