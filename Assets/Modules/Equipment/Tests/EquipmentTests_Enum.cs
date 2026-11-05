// using System.Collections.Generic;
// using NUnit.Framework;
//
// namespace Modules.Equipments
// {
//     public sealed partial class EquipmentTests
//     {
//         [Test]
//         public void AllKeys()
//         {
//             //Act:
//             IReadOnlyList<SlotType> allKeys = Equipment<SlotType, object>.Enum;
//             
//             //Assert:
//             Assert.AreEqual(4, allKeys.Count);
//             Assert.AreEqual(SlotType.HEAD, allKeys[0]);
//             Assert.AreEqual(SlotType.BODY, allKeys[1]);
//             Assert.AreEqual(SlotType.HANDS, allKeys[2]);
//             Assert.AreEqual(SlotType.LEGS, allKeys[3]);
//         }
//     }
// }