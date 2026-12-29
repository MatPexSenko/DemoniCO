using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class TrashView : MonoBehaviour
    {
        private CollectableComponent _item;
        private Renderer _visual;
        private MaterialPropertyBlock _highlight;

        private Stack<TrashView> _pool;
        private GameEntity _entity;
        private Rigidbody _body;

        internal void AttachPool(Stack<TrashView> pool, GameEntity entity)
        {
            _pool = pool;
            _entity = entity;
            _body = GetComponent<Rigidbody>();
        }

        internal GameEntity Spawn(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
            gameObject.SetActive(true);
            if (_body && !_body.isKinematic)
            {
                _body.position = position;
                _body.rotation = rotation;
                _body.linearVelocity = Vector3.zero;
                _body.angularVelocity = Vector3.zero;
                _body.WakeUp();
            }
            _item.Respawn();
            return _entity;
        }

        [Inject]
        private void Construct(CollectableComponent item)
        {
            _item = item;
            _visual = GetComponentInChildren<MeshRenderer>();
            _item.SelectionChanged += SetSelection;
            _item.Collected += Collect;
        }

        private void OnDestroy()
        {
            if (_item == null) return;
            _item.SelectionChanged -= SetSelection;
            _item.Collected -= Collect;
        }

        private void SetSelection(Transform origin)
        {
            if (!origin)
            {
                _visual.SetPropertyBlock(null);
                return;
            }
            _highlight ??= new MaterialPropertyBlock();
            _highlight.SetColor("_BaseColor", new Color(0.15f, 1f, 0.85f));
            _visual.SetPropertyBlock(_highlight);
        }

        private void Collect()
        {
            gameObject.SetActive(false);
            if (_pool == null || _pool.Count >= TrashFactory.MaxIdlePerPrefab)
            {
                Destroy(gameObject);
                return;
            }
            _visual.SetPropertyBlock(null);
            _pool.Push(this);
        }
    }
}
