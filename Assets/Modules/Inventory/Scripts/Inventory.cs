using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Modules.Inventories
{
    public sealed class Inventory<T>
    {
        public event Action<T, int> OnCountChanged;
        public event Action<T, int> OnCellAdded;
        public event Action<T> OnCellRemoved;

        [ShowInInspector]
        private readonly Dictionary<T, int> items = new();
        private readonly Dictionary<T, List<IObserver>> observers = new();

        public Inventory()
        {
        }

        public Inventory(IEnumerable<KeyValuePair<T, int>> items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            foreach (KeyValuePair<T, int> item in items)
            {
                (T key, int value) = item;
                this.Add(key, value);
            }
        }

        public Inventory(params KeyValuePair<T, int>[] items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            for (int i = 0, length = items.Length; i < length; i++)
            {
                (T key, int value) = items[i];
                this.Add(key, value);
            }
        }

        [Button]
        public bool Add(T item, int range = 1)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range));

            if (range == 0)
                return false;

            if (this.items.TryGetValue(item, out int count))
            {
                count += range;
                this.items[item] = count;
                this.NotifyAboutItemChanged(item, count);
            }
            else
            {
                this.items.Add(item, range);
                this.OnCellAdded?.Invoke(item, range);
                this.NotifyAboutItemChanged(item, range);
            }

            return true;
        }

        [Button]
        public bool Remove(T item, int range = 1)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range));

            if (range == 0)
                return false;

            if (!this.items.TryGetValue(item, out int count))
                return false;

            if (count < range)
                return false;

            count -= range;
            if (count > 0)
            {
                this.items[item] = count;
                this.NotifyAboutItemChanged(item, count);
            }
            else
            {
                this.items.Remove(item);
                this.NotifyAboutItemChanged(item, 0);
                this.OnCellRemoved?.Invoke(item);
            }

            return true;
        }

        public bool Has(T item, int count = 1)
        {
            return item == null
                ? throw new ArgumentNullException(nameof(item))
                : this.items.TryGetValue(item, out int current) && current >= count;
        }

        public int Count(T item)
        {
            return item == null
                ? throw new ArgumentNullException(nameof(item))
                : this.items.TryGetValue(item, out int count)
                    ? count
                    : 0;
        }

        public IReadOnlyCollection<KeyValuePair<T, int>> GetAll()
        {
            return this.items;
        }
        
        public interface IObserver
        {
            void OnStateChanged(int count);
        }

        public void Subscribe(T item, IObserver observer)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            if (!this.observers.TryGetValue(item, out List<IObserver> observers))
            {
                observers = new List<IObserver>();
                this.observers.Add(item, observers);
            }

            observers.Add(observer);
        }

        public void Unsubscribe(T item, IObserver observer)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            if (this.observers.TryGetValue(item, out List<IObserver> observers))
                observers.Remove(observer);
        }

        private void NotifyAboutItemChanged(T item, int count)
        {
            if (this.observers.TryGetValue(item, out List<IObserver> observers))
                for (int i = 0, length = observers.Count; i < length; i++)
                    observers[i].OnStateChanged(count);

            this.OnCountChanged?.Invoke(item, count);
        }
    }
}