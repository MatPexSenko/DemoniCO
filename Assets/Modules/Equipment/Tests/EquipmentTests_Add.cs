using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [TestCase(SlotType.Head)]
        [TestCase(SlotType.Body)]
        [TestCase(SlotType.Hands)]
        [TestCase(SlotType.Legs)]
        public void WhenAddNullItemThenException(SlotType type)
        {
            var equpment = new Equipment<SlotType, object>();
            Assert.Catch<ArgumentNullException>(() => equpment.Add(type, null));
        }

        [Test]
        public void WhenAddItemThenCountChanged()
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
            equpment.Add(SlotType.Head, helmet);

            //Assert:
            Assert.AreEqual(3, equpment.Count);
        }

        [TestCaseSource(nameof(AddCases))]
        public bool Add(Equipment<SlotType, object> equipment, SlotType type, object item)
        {
            return equipment.Add(type, item);
        }

        private static IEnumerable<TestCaseData> AddCases()
        {
            var sword = new object();
            var boots = new object();
            var helmet = new object();
            var armor = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Hands, sword).Returns(false).SetName("Sword");
            yield return new TestCaseData(equpment, SlotType.Legs, boots).Returns(false).SetName("Boots");
            yield return new TestCaseData(equpment, SlotType.Head, helmet).Returns(true).SetName("Helmet");
            yield return new TestCaseData(equpment, SlotType.Body, armor).Returns(true).SetName("Armor");
        }

        [TestCaseSource(nameof(WhenAdd_ThenOnAddedEventOccursCases))]
        public (SlotType, object) WhenAdd_ThenOnAddedEventOccurs(
            Equipment<SlotType, object> equipment,
            SlotType type,
            object item
        )
        {
            //Arrange:
            SlotType eventSlot = default;
            object eventItem = default;

            equipment.OnAdded += (s, i) =>
            {
                eventSlot = s;
                eventItem = i;
            };

            //Act:
            equipment.Add(type, item);

            return (eventSlot, eventItem);
        }

        private static IEnumerable<TestCaseData> WhenAdd_ThenOnAddedEventOccursCases()
        {
            var sword = new object();
            var boots = new object();
            var helmet = new object();
            var armor = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Hands, sword)
                .Returns(new ValueTuple<SlotType, object>(default, null))
                .SetName("Sword");

            yield return new TestCaseData(equpment, SlotType.Legs, boots)
                .Returns(new ValueTuple<SlotType, object>(default, null))
                .SetName("Boots");

            yield return new TestCaseData(equpment, SlotType.Head, helmet)
                .Returns(new ValueTuple<SlotType, object>(SlotType.Head, helmet))
                .SetName("Helmet");


            yield return new TestCaseData(equpment, SlotType.Body, armor)
                .Returns(new ValueTuple<SlotType, object>(SlotType.Body, armor))
                .SetName("Armor");
        }

        [TestCaseSource(nameof(WhenAdd_ThenOnChangedEventOccursCases))]
        public (SlotType, object, bool) WhenAdd_ThenOnChangedEventOccurs(
            Equipment<SlotType, object> equipment,
            SlotType type,
            object item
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
            equipment.Add(type, item);

            return (eventSlot, eventItem, eventOccupied);
        }

        private static IEnumerable<TestCaseData> WhenAdd_ThenOnChangedEventOccursCases()
        {
            var sword = new object();
            var boots = new object();
            var helmet = new object();
            var armor = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Hands, sword)
                .Returns(new ValueTuple<SlotType, object, bool>(default, null, false))
                .SetName("Sword");

            yield return new TestCaseData(equpment, SlotType.Legs, boots)
                .Returns(new ValueTuple<SlotType, object, bool>(default, null, false))
                .SetName("Boots");

            yield return new TestCaseData(equpment, SlotType.Head, helmet)
                .Returns(new ValueTuple<SlotType, object, bool>(SlotType.Head, helmet, true))
                .SetName("Helmet");
            

            yield return new TestCaseData(equpment, SlotType.Body, armor)
                .Returns(new ValueTuple<SlotType, object, bool>(SlotType.Body, armor, true))
                .SetName("Armor");
        }
    }
}