using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.PreAlpha
{
    public sealed class MenuSettings : MonoBehaviour
    {
        public const string SceneName = "LanguageSettings";
        private const string VolumeKey = "MainMenu.Volume";
        private const string VSyncKey = "MainMenu.VSync";

        [SerializeField] private UnityEngine.UI.Slider _volume;
        [SerializeField] private TextMeshProUGUI _volumeLabel;
        [SerializeField] private UnityEngine.UI.Toggle _vSync;
        [SerializeField] private TMP_Dropdown _language;
        private bool _closing;

        public static void ApplyPreferences()
        {
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, AudioListener.volume));
            QualitySettings.vSyncCount = PlayerPrefs.GetInt(VSyncKey, QualitySettings.vSyncCount);
        }

        private void Start()
        {
            if (!EventSystem.current)
                new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

            ApplyPreferences();
            _volume.SetValueWithoutNotify(AudioListener.volume);
            _volumeLabel.text = $"{Mathf.RoundToInt(AudioListener.volume * 100)}%";
            _vSync.SetIsOnWithoutNotify(QualitySettings.vSyncCount > 0);
            _volume.onValueChanged.AddListener(SetVolume);
            _vSync.onValueChanged.AddListener(SetVSync);
            _volume.Select();
        }

        private void Update()
        {
            if (_language.IsExpanded) return;
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true ||
                Gamepad.current?.buttonEast.wasPressedThisFrame == true)
                CloseSettings();
        }

        public void CloseSettings()
        {
            if (_closing) return;
            _closing = true;
            PlayerPrefs.Save();
            // LanguageSettings can also be started directly in the editor.
            var menu = FindAnyObjectByType<MainMenu>();
            if (!menu)
            {
                SceneManager.LoadSceneAsync("MainMenu");
                return;
            }
            if (!menu.CloseSettings(gameObject.scene, () => _closing = false))
                _closing = false;
        }

        private void SetVolume(float value)
        {
            AudioListener.volume = value;
            _volumeLabel.text = $"{Mathf.RoundToInt(value * 100)}%";
            PlayerPrefs.SetFloat(VolumeKey, value);
        }

        private void SetVSync(bool enabled)
        {
            QualitySettings.vSyncCount = enabled ? 1 : 0;
            PlayerPrefs.SetInt(VSyncKey, QualitySettings.vSyncCount);
        }
    }
}
