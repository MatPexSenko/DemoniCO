using System;
using UnityEngine;

namespace Game.PreAlpha
{
    public sealed class TranslationTable : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public string key;
            public string russian;
            public string english;
        }

        [SerializeField] private Entry[] _entries;

        public string Translate(string key, int language)
        {
            foreach (var entry in _entries)
            {
                if (entry.key == key)
                    return language == 1 ? entry.english : entry.russian;
            }

            Debug.LogWarning($"Missing translation: {key}", this);
            return key;
        }
    }
}
