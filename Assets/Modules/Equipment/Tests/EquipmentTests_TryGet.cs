using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Modules.Equipments
{
    public sealed partial class EquipmentTests
    {
        [TestCaseSource(nameof(TryGetCases))]
        public (bool, object) TryGet(Equipment<SlotType, object> equipment, SlotType slotType)
        {
            bool success = equipment.TryGet(slotType, out object item);
            return (success, item);
        }

        private static IEnumerable<TestCaseData> TryGetCases()
        {
            var sword = new object();
            var boots = new object();

            var equpment = new Equipment<SlotType, object>(
                new KeyValuePair<SlotType, object>(SlotType.Hands, sword),
                new KeyValuePair<SlotType, object>(SlotType.Legs, boots)
            );
            
            yield return new TestCaseData(equpment, SlotType.Hands)
                .Returns(new ValueTuple<bool, object>(true, sword))
                .SetName(nameof(SlotType.Hands));
            
            yield return new TestCaseData(equpment, SlotType.Legs)
                .Returns(new ValueTuple<bool, object>(true, boots))
                .SetName(nameof(SlotType.Legs));
            
            yield return new TestCaseData(equpment, SlotType.Body)
                .Returns(new ValueTuple<bool, object>(false, default))
                .SetName(nameof(SlotType.Body));
            
            yield return new TestCaseData(equpment, SlotType.Head)
                .Returns(new ValueTuple<bool, object>(false, default))
                .SetName(nameof(SlotType.Head));
        }
    }
}