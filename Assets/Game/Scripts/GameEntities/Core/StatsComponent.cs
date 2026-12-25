using System;
using UnityEngine;

namespace Game.GameEntities
{
    public class StatsComponent
    {
        public int Health;
        public int Stamina;
        public int Power;
        public int Intelegience;
        public int Agility;
        public int Faith;
        public int Radius;
        public int Adaptive;
        public int Armor;
        public int Lucky;
        public int CharacterLevel;

        [Serializable]
        public struct Settings
        {
            public int Health;
            public int Stamina;
            public int Power;
            public int Intelegience;
            public int Agility;
            public int Faith;
            public int Radius;
            public int Adaptive;
            public int Armor;
            public int Lucky;
            public int CharacterLevel;
        }

        public StatsComponent(Settings _settings)
        {
            Health = _settings.Health;
            Stamina = _settings.Stamina;
            Power = _settings.Power;
            Intelegience = _settings.Intelegience;
            Agility = _settings.Agility;
            Faith = _settings.Faith;
            Radius = _settings.Radius;
            Adaptive = _settings.Adaptive;
            Armor = _settings.Armor;
            Lucky = _settings.Lucky;
            CharacterLevel = _settings.CharacterLevel;
        } 
    }
}