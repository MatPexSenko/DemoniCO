using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [Test]
        public void WhenSetNullItem_ThenException()
        {
            //Arrange:
            var equpment = new Equipment<SlotType, object>();

            //Act:
            Assert.Catch<ArgumentNullException>(() => equpment.Set(SlotType.Head, null));
        }

        [Test]
        public void WhenSetNewItemThenCountChanged()
        {
            //Arrange:
            var sword = new object();
            var boots = new object();
            var helmet = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            //Act:
            equpment.Set(SlotType.Head, helmet);

            //Assert:
            Assert.AreEqual(3, equpment.Count);
        }


        [TestCaseSource(nameof(SetCases))]
        public void Set(Equipment<SlotType, object> equipment, SlotType type, object item, object expectedPrevious)
        {
            equipment.Set(type, item, out object actualPrevious);
            
            Assert.AreEqual(item, equipment.Get(type));
            Assert.AreEqual(expectedPrevious, actualPrevious);
        }

        private static IEnumerable<TestCaseData> SetCases()
        {
            var sword = new object();
            var boots = new object();
            var helmet = new object();
            var armor = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Legs, boots, boots).SetName("Boots -> Boots");
            yield return new TestCaseData(equpment, SlotType.Hands, armor, sword).SetName("Sword -> Armor");
            yield return new TestCaseData(equpment, SlotType.Legs, helmet, boots).SetName("Helmet -> Boots");
            yield return new TestCaseData(equpment, SlotType.Head, helmet, null).SetName("Null -> Helmet");
        }
    }
}