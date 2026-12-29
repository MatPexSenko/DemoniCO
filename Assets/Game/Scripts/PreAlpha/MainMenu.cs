using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.PreAlpha
{
    [RequireComponent(typeof(Canvas))]
    public sealed class MainMenu : MonoBehaviour
    {
        private const float ReferenceAspect = 16f / 9f;
        private const float ReferenceFov = 38.6f;

        [SerializeField] private Camera _portraitCamera;
        [SerializeField] private GameObject _mainPanel;
        [SerializeField] private UnityEngine.UI.Button _settingsButton;

        private bool _loading;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            FitCamera();

            _mainPanel.SetActive(true);
            MenuSettings.ApplyPreferences();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !DEVELOPMENT_BUILD
            ReleaseTimings.MenuReady(this);
#endif
        }

        private void OnEnable() => SceneManager.sceneUnloaded += OnSceneUnloaded;
        private void OnDisable() => SceneManager.sceneUnloaded -= OnSceneUnloaded;

        public void OpenSettings()
        {
            if (_loading || !_mainPanel.activeSelf) return;
            _mainPanel.SetActive(false);
            SceneManager.LoadSceneAsync(MenuSettings.SceneName, LoadSceneMode.Additive);
        }

        private void OnSceneUnloaded(Scene scene)
        {
            if (scene.name != MenuSettings.SceneName) return;
            _mainPanel.SetActive(true);
            _settingsButton.Select();
        }

        private void OnRectTransformDimensionsChange() => FitCamera();

        private void FitCamera()
        {
            if (!_portraitCamera || _portraitCamera.aspect <= 0f) return;

            var horizontal = Camera.VerticalToHorizontalFieldOfView(ReferenceFov, ReferenceAspect);
            _portraitCamera.fieldOfView = Camera.HorizontalToVerticalFieldOfView(horizontal,
                Mathf.Min(ReferenceAspect, _portraitCamera.aspect));
        }

        public void Play()
        {
            if (_loading) return;
            _loading = true;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !DEVELOPMENT_BUILD
            ReleaseTimings.BeginLevel();
#endif
            SceneManager.LoadSceneAsync("preAlpha");
        }

        public void Quit()
        {
            if (_loading) return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
