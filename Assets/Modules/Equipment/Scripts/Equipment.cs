using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Modules.Equipments
{
    public sealed class Equipment<K, V> : IEnumerable<KeyValuePair<K, V>>
        where K : Enum, IConvertible
    {
        public struct Slot
        {
            public V Value;
            public bool Occupied;
        }

        private static readonly K[] s_enum = (K[])Enum.GetValues(typeof(K));
        private static readonly EqualityComparer<V> sComparer = EqualityComparer<V>.Default;

        public event Action<K, V> OnAdded;
        public event Action<K, V> OnRemoved;
        public event Action<K, V, bool> OnChanged;

        public int Capacity => _slots.Length;
        public int Count => _count;
        
        public IEnumerable<K> AllSlotKeys   
        {
            get
            {
                for (int i = 0; i < _slots.Length; i++)
                {
                    yield return s_enum[i];
                }
            }
        }

        public IEnumerable<KeyValuePair<K, Slot>> AllSlots
        {
            get
            {
                for (int i = 0; i < _slots.Length; i++)
                {
                    yield return new KeyValuePair<K, Slot>(
                        s_enum[i],
                        _slots[i]
                    );
                }
            }
        }

        public IEnumerable<KeyValuePair<K, V>> ActiveSlots
        {
            get
            {
                foreach (var pair in this)
                    yield return pair;
            }
        }

        [ShowInInspector]
        private readonly Slot[] _slots;

        private readonly Dictionary<K, List<IEquipmentSlotObserver<K, V>>> _observers = new();

        private int _count;

        public Equipment()
        {
            int length = s_enum.Length;

            _slots = new Slot[length];

            for (int i = 0; i < length; i++)
                _slots[i] = new Slot();
        }

        public Equipment(IEnumerable<KeyValuePair<K, V>> items) : this()
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            foreach (var item in items)
                Add(item);
        }

        public Equipment(params KeyValuePair<K, V>[] items) : this()
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            for (int i = 0; i < items.Length; i++)
                Add(items[i]);
        }

        public V Get(K key)
        {
            ref Slot slot = ref GetSlot(key);

            if (!slot.Occupied)
                throw new Exception($"Slot {key} is empty");

            return slot.Value;
        }

        public bool TryGet(K key, out V value)
        {
            ref Slot slot = ref GetSlot(key);

            if (slot.Occupied)
            {
                value = slot.Value;
                return true;
            }

            value = default;
            return false;
        }

        public bool Add(KeyValuePair<K, V> item)
        {
            return Add(item.Key, item.Value);
        }

        [Button]
        public bool Add(K key, V value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            ref Slot slot = ref GetSlot(key);

            if (slot.Occupied)
                return false;

            slot.Value = value;
            slot.Occupied = true;
            _count++;

            NotifyAboutSlotChanged(key, value, true);
            OnAdded?.Invoke(key, value);

            return true;
        }

        [Button]
        public bool Remove(K key)
        {
            return Remove(key, out _);
        }

        public bool Remove(K key, out V value)
        {
            ref Slot slot = ref GetSlot(key);

            if (!slot.Occupied)
            {
                value = default;
                return false;
            }

            value = slot.Value;

            slot.Value = default;
            slot.Occupied = false;
            _count--;

            NotifyAboutSlotChanged(key, default, false);
            OnRemoved?.Invoke(key, value);

            return true;
        }

        public bool IsFree(K key)
        {
            return !GetSlot(key).Occupied;
        }

        public bool IsOccupied(K key)
        {
            return GetSlot(key).Occupied;
        }

        [Button]
        public void Set(K key, V value)
        {
            Set(key, value, out _);
        }

        public void Set(K key, V value, out V previous)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            ref Slot slot = ref GetSlot(key);

            if (slot.Occupied)
            {
                previous = slot.Value;

                if (!sComparer.Equals(previous, value))
                {
                    slot.Value = value;
                    NotifyAboutSlotChanged(key, value, true);
                }
            }
            else
            {
                previous = default;

                slot.Value = value;
                slot.Occupied = true;
                _count++;

                NotifyAboutSlotChanged(key, value, true);
                OnAdded?.Invoke(key, value);
            }
        }

        [Button]
        public bool Clear()
        {
            if (_count == 0)
                return false;

            for (int i = 0; i < _slots.Length; i++)
            {
                ref Slot slot = ref _slots[i];

                if (!slot.Occupied)
                    continue;

                slot.Value = default;
                slot.Occupied = false;

                K key = s_enum[i];

                NotifyAboutSlotChanged(key, default, false);
            }

            _count = 0;
            return true;
        }

        private ref Slot GetSlot(K key)
        {
            int index = key.ToInt32(null);
            return ref _slots[index];
        }

        public void Subscribe(K key, IEquipmentSlotObserver<K, V> observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            if (!_observers.TryGetValue(key, out var list))
            {
                list = new List<IEquipmentSlotObserver<K, V>>();
                _observers.Add(key, list);
            }

            list.Add(observer);
        }

        public void Unsubscribe(K key, IEquipmentSlotObserver<K, V> observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            if (_observers.TryGetValue(key, out var list))
                list.Remove(observer);
        }

        private void NotifyAboutSlotChanged(K key, V value, bool occupied)
        {
            if (_observers.TryGetValue(key, out var list))
            {
                for (int i = 0; i < list.Count; i++)
                    list[i].OnStateChanged(key, value, occupied);
            }

            OnChanged?.Invoke(key, value, occupied);
        }

        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].Occupied)
                    continue;

                yield return new KeyValuePair<K, V>(s_enum[i], _slots[i].Value);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}