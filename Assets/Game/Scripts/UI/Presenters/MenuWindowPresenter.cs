using System;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using DG.Tweening;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class MenuWindowPresenter : IDisposable
    {
        private const float SizeChangeDuration = 0.5f;

        private readonly SettingsSaver _settingsSaver;
        private readonly ISaveData _saveData;

        private Tween _maskTween;
        private MenuWindow _window;

        public MenuWindowPresenter(SettingsSaver settingsSaver, ISaveData saveData)
        {
            _settingsSaver = settingsSaver.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
        }

        public event Action PlayButtonClicked;

        public void View(MenuWindow window)
        {
            window.ThrowIfNull();

            Unsubscribe();

            _window = window;
            _window.Enable();
            _window.BricksSmashedValueText.SetText(_saveData.BricksSmashCount);

            Subscribe();
            EnableMainGroup();
        }

        public void StopView()
        {
            Unsubscribe();

            if (_window == null)
            {
                return;
            }

            _window.Disable();
            _window = null;
        }

        public void Dispose()
        {
            Unsubscribe();
            _maskTween?.Kill();

            _window = null;
            _maskTween = null;
        }

        private void Subscribe()
        {
            _window.SFXToggle.Subscribe(OnSFXToggleClick);
            _window.MusicToggle.Subscribe(OnMusicToggleClick);

            _window.PlayButton.Subscribe(OnPlayButtonClick);
            _window.BackButton.Subscribe(OnBackButtonClick);
            _window.SettingsButton.Subscribe(OnSettingsButtonClick);
        }

        private void OnMusicToggleClick(bool isOn)
        {
            _settingsSaver.SaveMusic(isOn);
        }

        private void OnSFXToggleClick(bool isOn)
        {
            _settingsSaver.SaveSFX(isOn);
        }

        private void Unsubscribe()
        {
            if (_window == null)
            {
                return;
            }

            _window.SFXToggle.Unsubscribe(OnSFXToggleClick);
            _window.MusicToggle.Unsubscribe(OnMusicToggleClick);

            _window.PlayButton.Unsubscribe(OnPlayButtonClick);
            _window.BackButton.Unsubscribe(OnBackButtonClick);
            _window.SettingsButton.Unsubscribe(OnSettingsButtonClick);
        }

        private void OnPlayButtonClick()
        {
            PlayButtonClicked?.Invoke();
        }

        private void OnBackButtonClick()
        {
            HideGroups(EnableMainGroup);
        }

        private void OnSettingsButtonClick()
        {
            HideGroups(EnableSettingsGroup);
        }

        private void EnableMainGroup()
        {
            _window.MenuGroup.Enable();
            _window.BackButton.Disable();
            _window.SettingsGroup.Disable();
            _window.SettingsButton.Enable();

            ResetMask();
        }

        private void EnableSettingsGroup()
        {
            _window.MenuGroup.Disable();
            _window.BackButton.Enable();
            _window.SettingsGroup.Enable();
            _window.SettingsButton.Disable();

            ResetMask();
        }

        private void HideGroups(Action onComplete)
        {
            _window.RaycastBlock.Enable();

            _maskTween?.Kill();
            _maskTween = _window.Mask
                .DOSizeDelta(new(0f, _window.MaskDefaultSize.y), SizeChangeDuration)
                .OnComplete(onComplete.Invoke);
        }

        private void ResetMask()
        {
            _maskTween?.Kill();
            _maskTween = _window.Mask
                .DOSizeDelta(_window.MaskDefaultSize, SizeChangeDuration)
                .OnComplete(_window.RaycastBlock.Disable);
        }
    }
}
