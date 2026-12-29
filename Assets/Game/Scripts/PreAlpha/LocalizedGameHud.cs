using Game.GameEntities;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.PreAlpha
{
    public sealed class LocalizedGameHud : MonoBehaviour
    {
        [SerializeField] private GameEntity _player;
        [SerializeField] private TextMeshProUGUI _trash;
        [SerializeField] private TextMeshProUGUI _dirt;
        [SerializeField] private TextMeshProUGUI _progress;
        [SerializeField] private LocalizedText _result;

        [Inject] private CleanlinessManager _cleanliness;
        private HealthComponent _health;

        private void Start()
        {
            _health = _player.Get<HealthComponent>();
            Subscribe();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !DEVELOPMENT_BUILD
            ReleaseTimings.HudReady(this);
#endif
        }

        private void OnEnable()
        {
            // The first OnEnable runs before the player's Zenject context is ready.
            if (_health != null) Subscribe();
        }

        private void Subscribe()
        {
            _health.OnDeath += ShowDefeat;
            _cleanliness.ProgressChanged += UpdateCounters;
            _cleanliness.OnVictory += ShowVictory;
            UpdateCounters();
            if (_cleanliness.HasWon) ShowVictory();
            else if (!_health.IsAlive) ShowDefeat();
        }

        private void OnDisable()
        {
            if (_health == null) return;
            _health.OnDeath -= ShowDefeat;
            _cleanliness.ProgressChanged -= UpdateCounters;
            _cleanliness.OnVictory -= ShowVictory;
        }

        private void UpdateCounters()
        {
            _trash.SetText("{0}", _cleanliness.TrashRemaining);
            _dirt.SetText("{0}", _cleanliness.DirtRemaining);
            int total = _cleanliness.InitialCount;
            int percent = total == 0 ? 0 : _cleanliness.CleanedCount * 100 / total;
            _progress.SetText("{0}%", percent);
        }

        private void ShowVictory() => ShowResult("Victory");
        private void ShowDefeat() => ShowResult("Death");

        private void ShowResult(string key)
        {
            if (_result.gameObject.activeSelf) return;
            _result.SetEntry(key);
            _result.gameObject.SetActive(true);
        }
    }
}
