using System;
using TMPro;
using UnityEngine;

namespace Game.PreAlpha
{
    [RequireComponent(typeof(TMP_Dropdown))]
    public sealed class LanguageManager : MonoBehaviour
    {
        private const string Preference = "Language";
        private TMP_Dropdown _dropdown;

        public static event Action LanguageChanged;
        public static int CurrentLanguage => PlayerPrefs.GetInt(Preference, 0) == 1 ? 1 : 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetListeners() => LanguageChanged = null;

        private void OnEnable()
        {
            _dropdown = GetComponent<TMP_Dropdown>();
            _dropdown.SetValueWithoutNotify(CurrentLanguage);
            _dropdown.onValueChanged.AddListener(SetLanguage);
        }

        private void OnDisable() => _dropdown.onValueChanged.RemoveListener(SetLanguage);

        public void SetLanguage(int languageIndex)
        {
            if (languageIndex < 0 || languageIndex > 1) return;
            _dropdown.SetValueWithoutNotify(languageIndex);
            if (languageIndex == CurrentLanguage) return;

            PlayerPrefs.SetInt(Preference, languageIndex);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }
    }
}
