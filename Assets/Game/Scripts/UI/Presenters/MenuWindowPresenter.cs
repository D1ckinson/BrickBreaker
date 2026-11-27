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
    public class MenuWindowPresenter : WindowPresenter<MenuWindow>
    {
        private const float SizeChangeDuration = 0.5f;

        private readonly SettingsSaver _settingsSaver;
        private readonly ISaveData _saveData;

        private Tween _maskTween;

        public MenuWindowPresenter(SettingsSaver settingsSaver, ISaveData saveData)
        {
            _settingsSaver = settingsSaver.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
        }

        public event Action PlayButtonClicked;

        protected override void OnView()
        {
            Window.Enable();
            Window.BricksSmashedValueText.SetText(_saveData.BricksSmashCount);

            EnableMainGroup();
        }

        protected override void Subscribe()
        {
            Window.SFXToggle.Subscribe(_settingsSaver.SaveSFX);
            Window.MusicToggle.Subscribe(_settingsSaver.SaveMusic);

            Window.PlayButton.Subscribe(OnPlayButtonClick);
            Window.BackButton.Subscribe(OnBackButtonClick);
            Window.SettingsButton.Subscribe(OnSettingsButtonClick);
        }

        protected override void Unsubscribe()
        {
            if (Window == null)
            {
                return;
            }

            Window.SFXToggle.Unsubscribe(_settingsSaver.SaveSFX);
            Window.MusicToggle.Unsubscribe(_settingsSaver.SaveMusic);

            Window.PlayButton.Unsubscribe(OnPlayButtonClick);
            Window.BackButton.Unsubscribe(OnBackButtonClick);
            Window.SettingsButton.Unsubscribe(OnSettingsButtonClick);
        }

        protected override void OnStopView()
        {
            _maskTween?.Kill();
            _maskTween = null;
        }

        protected override void OnDispose()
        {
            OnStopView();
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
            Window.MenuGroup.Enable();
            Window.BackButton.Disable();
            Window.SettingsGroup.Disable();
            Window.SettingsButton.Enable();

            ResetMask();
        }

        private void EnableSettingsGroup()
        {
            Window.MenuGroup.Disable();
            Window.BackButton.Enable();
            Window.SettingsGroup.Enable();
            Window.SettingsButton.Disable();

            ResetMask();
        }

        private void HideGroups(Action onComplete)
        {
            Window.RaycastBlock.Enable();

            _maskTween?.Kill();
            _maskTween = Window.Mask
                .DOSizeDelta(new(0f, Window.MaskDefaultSize.y), SizeChangeDuration)
                .OnComplete(onComplete.Invoke);
        }

        private void ResetMask()
        {
            _maskTween?.Kill();
            _maskTween = Window.Mask
                .DOSizeDelta(Window.MaskDefaultSize, SizeChangeDuration)
                .OnComplete(Window.RaycastBlock.Disable);
        }
    }
}
