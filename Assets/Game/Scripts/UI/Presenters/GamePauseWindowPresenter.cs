using System;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class GamePauseWindowPresenter : WindowPresenter<GamePauseWindow>
    {
        private readonly SettingsSaver _settingsSaver;
        private readonly ISaveData _saveData;

        public GamePauseWindowPresenter(SettingsSaver settingsSaver, ISaveData saveData)
        {
            _settingsSaver = settingsSaver.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
        }

        public event Action ExitPressed;
        public event Action ContinuePressed;

        protected override void OnView()
        {
            Window.Disable();
            Window.ConfirmQuitDialog.Disable();

            Window.SFXToggle.SetIsOnWithoutNotify(_saveData.IsSFXEnable);
            Window.MusicToggle.SetIsOnWithoutNotify(_saveData.IsMusicEnable);
        }

        protected override void Subscribe()
        {
            Window.YesButton.Subscribe(OnYesButtonClick);
            Window.ResumeButton.Subscribe(OnResumeButtonClick);
            Window.NoButton.Subscribe(Window.ConfirmQuitDialog.Disable);
            Window.QuitButton.Subscribe(Window.ConfirmQuitDialog.Enable);

            Window.SFXToggle.Subscribe(_settingsSaver.SaveSFX);
            Window.MusicToggle.Subscribe(_settingsSaver.SaveMusic);
        }

        protected override void Unsubscribe()
        {
            if (Window == null)
            {
                return;
            }

            Window.YesButton.Unsubscribe(OnYesButtonClick);
            Window.ResumeButton.Unsubscribe(OnResumeButtonClick);
            Window.NoButton.Unsubscribe(Window.ConfirmQuitDialog.Disable);
            Window.QuitButton.Unsubscribe(Window.ConfirmQuitDialog.Enable);

            Window.SFXToggle.Unsubscribe(_settingsSaver.SaveSFX);
            Window.MusicToggle.Unsubscribe(_settingsSaver.SaveMusic);
        }

        private void OnYesButtonClick()
        {
            ExitPressed?.Invoke();
        }

        private void OnResumeButtonClick()
        {
            ContinuePressed?.Invoke();
        }
    }
}
