#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Game.PreAlpha
{
    // Opt in with -measureLoadTimes. Results go to the player log after both measurements.
    internal static class ReleaseTimings
    {
        private static bool _enabled;
        private static long _loadStart;
        private static double _startupMs;
        private static int _menuSync;

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        private static extern bool GetProcessTimes(IntPtr process, out long created,
            out long exited, out long kernelTime, out long userTime);

        [DllImport("kernel32.dll")]
        private static extern void GetSystemTimePreciseAsFileTime(out long utcTime);

        internal static void MenuReady(MainMenu menu)
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-measureLoadTimes") < 0)
                return;

            _enabled = true;
            Application.runInBackground = true;
            // Keep the experiment consistent without writing to PlayerPrefs.
            QualitySettings.vSyncCount = 1;
            menu.StartCoroutine(MenuFrame(menu));
        }

        private static IEnumerator MenuFrame(MainMenu menu)
        {
            yield return new WaitForEndOfFrame();
            GetSystemTimePreciseAsFileTime(out long rendered);
            if (!GetProcessTimes(GetCurrentProcess(), out long created, out _, out _, out _)
                || rendered < created)
            {
                Debug.LogError("ReleaseTimings: cannot read the process creation time.");
                Application.Quit(1);
                yield break;
            }

            _startupMs = (rendered - created) / (double)TimeSpan.TicksPerMillisecond;
            _menuSync = QualitySettings.vSyncCount;
            yield return new WaitForSecondsRealtime(2f);
            menu.Play();
        }

        internal static void BeginLevel()
        {
            if (_enabled)
                _loadStart = Stopwatch.GetTimestamp();
        }

        internal static void HudReady(LocalizedGameHud hud)
        {
            if (_enabled && _loadStart != 0)
                hud.StartCoroutine(LevelFrame());
        }

        private static IEnumerator LevelFrame()
        {
            yield return new WaitForEndOfFrame();
            long ticks = Stopwatch.GetTimestamp() - _loadStart;
            double levelMs = ticks * 1000.0 / Stopwatch.Frequency;
            _enabled = false;
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "RELEASE_TIMINGS;{0:O};{1};{2:F3};{3:F3};{4};{5};{6};{7};{8};{9};{10};{11};{12}",
                DateTime.UtcNow, Application.buildGUID, _startupMs, levelMs,
                _menuSync, QualitySettings.vSyncCount, Screen.width, Screen.height,
                QualitySettings.names[QualitySettings.GetQualityLevel()],
                Screen.currentResolution.refreshRateRatio.value, SystemInfo.graphicsDeviceType,
                QualitySettings.antiAliasing, QualitySettings.shadowDistance));
            yield return null;
            Application.Quit();
        }
    }
}
#endif
