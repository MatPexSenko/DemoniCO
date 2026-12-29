using System;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Game.GameEntities
{
    public sealed class SpawnTrashOnBreakComponent : IInitializable, IDisposable
    {
        [Serializable]
        public sealed class Settings
        {
            public GameEntity BasePrefab;
            public GameEntity ShardPrefab;
            public GameEntity[] ShardVariants = Array.Empty<GameEntity>();
            [Min(1)] public int MinCount = 3;
            [Min(1)] public int MaxCount = 5;
            [Min(0f)] public float SpawnRadius = 0.45f;
            [Min(0f)] public float Impulse = 0.12f;
        }

        private readonly FragileComponent _fragile;
        private readonly TrashFactory _factory;
        private readonly Settings _settings;
        private readonly GameObject _owner;

        public SpawnTrashOnBreakComponent(FragileComponent fragile, TrashFactory factory,
            Settings settings, GameObject owner)
        {
            _fragile = fragile;
            _factory = factory;
            _settings = settings;
            _owner = owner;
        }

        public void Initialize()
        {
            _factory.Prepare(_settings.BasePrefab, _owner, 1);
            int variants = _settings.ShardVariants?.Length ?? 0;
            int count = Mathf.Max(_settings.MinCount, _settings.MaxCount);
            if (variants == 0)
                _factory.Prepare(_settings.ShardPrefab, _owner, count);
            else
                foreach (var prefab in _settings.ShardVariants)
                    _factory.Prepare(prefab, _owner, (count + variants - 1) / variants);
            _fragile.OnBroken += Spawn;
        }

        private void Spawn(Vector3 point, Vector3 normal)
        {
            var rotation = Quaternion.FromToRotation(Vector3.up, normal);
            var basePrefab = _settings.BasePrefab;
            if (basePrefab)
            {
                float height = basePrefab.TryGetComponent<BoxCollider>(out var box)
                    ? box.size.y * basePrefab.transform.localScale.y * 0.5f + 0.01f
                    : 0.09f;
                _factory.Create(basePrefab, _owner, point + normal * height, rotation);
            }

            int variants = _settings.ShardVariants?.Length ?? 0;
            if (variants == 0 && !_settings.ShardPrefab) return;
            int first = variants > 0 ? Random.Range(0, variants) : 0;
            int count = Random.Range(_settings.MinCount, Mathf.Max(_settings.MinCount, _settings.MaxCount) + 1);
            float angle = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                var prefab = variants > 0 ? _settings.ShardVariants[(first + i) % variants] : _settings.ShardPrefab;
                if (!prefab) continue;

                var direction = Quaternion.AngleAxis(angle + i * 360f / count, normal) *
                                (rotation * Vector3.forward);
                float clearance = prefab.TryGetComponent<BoxCollider>(out var shardBox)
                    ? Vector3.Scale(shardBox.size, prefab.transform.localScale).magnitude * 0.5f + 0.01f
                    : 0.22f;
                var position = point + normal * Mathf.Max(0.22f, clearance) + direction * _settings.SpawnRadius;
                var shard = _factory.Create(prefab, _owner, position, Random.rotation);
                if (shard.TryGetComponent<Rigidbody>(out var body))
                    body.AddForce((direction + normal) * _settings.Impulse, ForceMode.Impulse);
            }
        }

        public void Dispose() => _fragile.OnBroken -= Spawn;
    }
}
