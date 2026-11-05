using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [TestCaseSource(nameof(RemoveCases))]
        public (bool, object) Remove(Equipment<SlotType, object> equipment, SlotType type)
        {
            bool success = equipment.Remove(type, out object item);
            return (success, item);
        }

        private static IEnumerable<TestCaseData> RemoveCases()
        {
            var sword = new object();
            var boots = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Hands)
                .Returns((true, sword))
                .SetName("Sword");

            yield return new TestCaseData(equpment, SlotType.Legs)
                .Returns((true, boots))
                .SetName("Boots");

            yield return new TestCaseData(equpment, SlotType.Head)
                .Returns(new ValueTuple<bool, object>(false, null))
                .SetName("Helmet");

            yield return new TestCaseData(equpment, SlotType.Body)
                .Returns(new ValueTuple<bool, object>(false, null))
                .SetName("Armor");
        }

        [TestCaseSource(nameof(WhenRemoved_ThenOnRemovedEventOccursCases))]
        public (SlotType, object) WhenRemove_ThenOnRemovedEventOccurs(Equipment<SlotType, object> equipment,
            SlotType type)
        {
            //Arrange:
            SlotType eventSlot = default;
            object eventItem = default;

            equipment.OnRemoved += (slotType, slotItem) =>
            {
                eventSlot = slotType;
                eventItem = slotItem;
            };

            //Act:
            equipment.Remove(type);

            return (eventSlot, eventItem);
        }

        private static IEnumerable<TestCaseData> WhenRemoved_ThenOnRemovedEventOccursCases()
        {
            var sword = new object();
            var boots = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Hands)
                .Returns(new ValueTuple<SlotType, object>(SlotType.Hands, sword))
                .SetName("Sword");

            yield return new TestCaseData(equpment, SlotType.Legs)
                .Returns(new ValueTuple<SlotType, object>(SlotType.Legs, boots))
                .SetName("Boots");

            yield return new TestCaseData(equpment, SlotType.Head)
                .Returns(new ValueTuple<SlotType, object>(default, null))
                .SetName("Helmet");

            yield return new TestCaseData(equpment, SlotType.Body)
                .Returns(new ValueTuple<SlotType, object>(default, null))
                .SetName("Armor");
        }


        [TestCaseSource(nameof(WhenRemoved_ThenOnChangedEventOccursCases))]
        public (SlotType, object, bool) WhenRemove_ThenOnChangedEventOccurs(
            Equipment<SlotType, object> equipment,
            SlotType type
        )
        {
            //Arrange:
            SlotType eventSlot = default;
            object eventItem = default;
            bool eventOccupied = default;

            equipment.OnChanged += (slotType, slotItem, slotOccupied) =>
            {
                eventSlot = slotType;
                eventItem = slotItem;
                eventOccupied = slotOccupied;
            };

            //Act:
            equipment.Remove(type);

            //Assert:
            return (eventSlot, eventItem, eventOccupied);
        }

        private static IEnumerable<TestCaseData> WhenRemoved_ThenOnChangedEventOccursCases()
        {
            var sword = new object();
            var boots = new object();
        
            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );
        
            yield return new TestCaseData(equpment, SlotType.Hands)
                .Returns(new ValueTuple<SlotType, object, bool>(SlotType.Hands, null, false))
                .SetName("Sword");
        
            yield return new TestCaseData(equpment, SlotType.Legs)
                .Returns(new ValueTuple<SlotType, object, bool>(SlotType.Legs, null, false))
                .SetName("Boots");
        
            yield return new TestCaseData(equpment, SlotType.Head)
                .Returns(new ValueTuple<SlotType, object, bool>(default, null, false))
                .SetName("Helmet");
        
            yield return new TestCaseData(equpment, SlotType.Body)
                .Returns(new ValueTuple<SlotType, object, bool>(default, null, false))
                .SetName("Armor");
        }

        [Test]
        public void WhenRemoveItemThenCountChanged()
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
            equpment.Remove(SlotType.Hands);

            //Assert:
            Assert.AreEqual(1, equpment.Count);
        }
    }
}