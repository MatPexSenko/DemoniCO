using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [Test]
        public void EnumerateWithItems()
        {
            //Arrange:
            var head = new object();
            var sword = new object();
            var boots = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Head, head),
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            //Assert:
            Assert.AreEqual(new KeyValuePair<SlotType, object>[]
            {
                new(SlotType.Head, head),
                new(SlotType.Hands, sword),
                new(SlotType.Legs, boots)
            }, equpment.ToArray());
        }
    }
}