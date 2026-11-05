using NUnit.Framework;

namespace Modules.Inventories
{
    public sealed class InventoryTests_Observer
    {
        [Test]
        public void Subscribe()
        {
            //Arrange:
            const string sword = "Sword";
            const string boots = "Boots";

            const int countToAdd = 5;
            
            var inventory = new Inventory<string>();
            var observer = new MockObserver();

            //Pre-assert:
            Assert.Zero(observer.Count);
            inventory.Subscribe(sword, observer);

            //Act:
            inventory.Add(sword, countToAdd);
            inventory.Add(boots, 3333);

            //Assert:
            Assert.AreEqual(countToAdd, observer.Count);
        }

        private sealed class MockObserver : Inventory<string>.IObserver
        {
            public int Count;

            public void OnStateChanged(int count)
            {
                this.Count = count;
            }
        }
    }
}