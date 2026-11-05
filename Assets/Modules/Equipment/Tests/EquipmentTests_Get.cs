using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [TestCaseSource(nameof(GetCases))]
        public object Get(Equipment<SlotType, object> equipment, SlotType slotType)
        {
            return equipment.Get(slotType);
        }

        private static IEnumerable<TestCaseData> GetCases()
        {
            var sword = new object();
            var boots = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );

            yield return new TestCaseData(equpment, SlotType.Hands)
                .Returns(sword)
                .SetName(nameof(SlotType.Hands));

            yield return new TestCaseData(equpment, SlotType.Legs)
                .Returns(boots)
                .SetName(nameof(SlotType.Legs));
        }

        [TestCase(SlotType.Body)]
        [TestCase(SlotType.Head)]
        [TestCase(SlotType.Hands)]
        [TestCase(SlotType.Legs)]
        public void WhenGetEmptyItem_ThenException(SlotType slotType)
        {
            //Arrange:
            var equpment = new Equipment<SlotType, object>();

            //Act:
            Assert.Catch<Exception>(() => equpment.Get(slotType));
        }
    }
}