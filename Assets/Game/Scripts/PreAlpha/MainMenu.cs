using System;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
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
        [SerializeField] private TMP_Text _playLabel;
        [SerializeField] private TMP_Text _settingsLabel;

        private bool _loading;
        private AsyncOperationHandle<SceneInstance> _settingsScene;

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

        public void OpenSettings() => Load(MenuSettings.SceneName, LoadSceneMode.Additive, _settingsLabel);

        public void Play() => Load("preAlpha", LoadSceneMode.Single, _playLabel);

        private void Load(string address, LoadSceneMode mode, TMP_Text label)
        {
            if (_loading || !_mainPanel.activeSelf) return;
            _loading = true;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !DEVELOPMENT_BUILD
            if (mode == LoadSceneMode.Single) ReleaseTimings.BeginLevel();
#endif
            var previous = label.text;
            label.text = LanguageManager.CurrentLanguage == 1 ? "LOADING..." : "ЗАГРУЗКА...";
            try
            {
                var operation = Addressables.LoadSceneAsync(address, mode);
                operation.Completed += result =>
                {
                    if (result.Status != AsyncOperationStatus.Succeeded)
                    {
                        var error = result.OperationException;
                        Addressables.Release(result);
                        if (this) LoadFailed(label, previous, address, error);
                        return;
                    }

                    // Single scenes are released automatically by Addressables on scene unload.
                    if (mode == LoadSceneMode.Single) return;
                    if (!this)
                    {
                        Addressables.UnloadSceneAsync(result);
                        return;
                    }

                    _settingsScene = result;
                    label.text = previous;
                    _mainPanel.SetActive(false);
                    _loading = false;
                };
            }
            catch (Exception error)
            {
                LoadFailed(label, previous, address, error);
            }
        }

        private void LoadFailed(TMP_Text label, string previous, string address, Exception error)
        {
            _loading = false;
            label.text = previous;
            Debug.LogError($"Could not load {address}. {error}", this);
        }

        internal bool CloseSettings(Scene scene, Action onFailure)
        {
            if (_loading || !_settingsScene.IsValid() || _settingsScene.Result.Scene != scene) return false;
            _loading = true;
            try
            {
                Addressables.UnloadSceneAsync(_settingsScene).Completed += result =>
                {
                    if (result.Status == AsyncOperationStatus.Succeeded || !this) return;
                    _loading = false;
                    Debug.LogException(result.OperationException, this);
                    onFailure();
                };
                return true;
            }
            catch (Exception error)
            {
                _loading = false;
                Debug.LogException(error, this);
                return false;
            }
        }

        private void OnSceneUnloaded(Scene scene)
        {
            if (scene.name != MenuSettings.SceneName) return;
            _settingsScene = default;
            _loading = false;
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

        public void Quit()
        {
            if (_loading || !_mainPanel.activeSelf) return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
