using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class TrashView : MonoBehaviour
    {
        private CollectableComponent _item;
        private Renderer _visual;
        private MaterialPropertyBlock _highlight;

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
            Destroy(gameObject);
        }
    }
}
