using System;
using EFTEffectManager;
using UnityEngine;

namespace BreathFX.Hud
{
    internal sealed class BreathingVignette : MonoBehaviour
    {
        private const float FadeInSeconds = 1.25f;
        private const float FadeOutSeconds = 0.4f;

        private FastVignetteHandle _vignette;
        private float _appliedRange = -1f;
        private string _appliedColorHex;

        internal void Initialize()
        {
            EnsureVignette();
        }

        internal void Tick(bool holding, float breath)
        {
            EnsureVignette();

            if (_vignette == null)
            {
                return;
            }

            float target = 0f;
            if (Settings.ShowBreathVignette.Value && holding)
            {
                float t = Mathf.InverseLerp(1f, 0f, Mathf.Clamp01(breath));
                target = Mathf.SmoothStep(0f, 1f, t) * Mathf.Clamp01(Settings.VignetteStrength.Value);
            }

            _vignette.SetStrength(target);
        }

        internal void Hide()
        {
            if (_vignette == null)
            {
                return;
            }

            _vignette.Stop();
            _vignette = null;
        }

        private void EnsureVignette()
        {
            float range = Mathf.Clamp01(Settings.VignetteRange.Value);
            string hex = Settings.VignetteColor.Value;
            Color color = ConfiguredColor();

            if (_vignette != null && _vignette.IsAlive)
            {
                if (!Mathf.Approximately(range, _appliedRange))
                {
                    _appliedRange = range;
                    _vignette.Range = range;
                }

                if (!string.Equals(hex, _appliedColorHex, StringComparison.OrdinalIgnoreCase))
                {
                    _appliedColorHex = hex;
                    _vignette.Color = color;
                }

                return;
            }

            _vignette?.Stop();
            _appliedRange = range;
            _appliedColorHex = hex;

            _vignette = FastVignette.Create(new FastVignetteOptions
            {
                Color = color,
                Range = range,
                Strength = 0f,
                FadeIn = FadeInSeconds,
                FadeOut = FadeOutSeconds,
                SortingOrder = -100,
                UnscaledTime = false
            });
        }

        private static Color ConfiguredColor()
        {
            string hex = Settings.VignetteColor.Value;
            return !string.IsNullOrWhiteSpace(hex)
                   && ColorUtility.TryParseHtmlString(hex.Trim(), out Color parsed)
                ? parsed
                : Color.black;
        }

        private void OnDisable()
        {
            Hide();
        }

        private void OnDestroy()
        {
            Hide();
        }
    }
}
