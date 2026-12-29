using TMPro;
using UnityEngine;

namespace Game.PreAlpha
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private TranslationTable _table;
        [SerializeField] private string _key;
        private TextMeshProUGUI _text;

        private void Awake() => _text = GetComponent<TextMeshProUGUI>();

        private void OnEnable()
        {
            LanguageManager.LanguageChanged += UpdateText;
            UpdateText();
        }

        private void OnDisable() => LanguageManager.LanguageChanged -= UpdateText;

        public void SetEntry(string key)
        {
            _key = key;
            if (isActiveAndEnabled) UpdateText();
        }

        private void UpdateText() => _text.text = _table.Translate(_key, LanguageManager.CurrentLanguage);
    }
}
