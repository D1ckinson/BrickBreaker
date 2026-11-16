using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using UnityEngine.Audio;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class SettingApplier
    {
        private readonly AudioMixer _audioMixer;
        private readonly SettingApplierSettings _setting;
        private readonly ISaveData _saveData;

        public SettingApplier(
            GameConfig gameConfig,
            AudioConfig audioConfig,
            ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();

            gameConfig.ThrowIfNull();
            audioConfig.ThrowIfNull();

            _setting = gameConfig.SettingApplierSettings;
            _audioMixer = audioConfig.AudioMixer.ThrowIfNull();
        }

        public void ApplyAll()
        {
            ApplySFX();
            ApplyMusic();
        }

        public void ApplyMusic()
        {
            float soundValue = GetSoundValue(_saveData.IsMusicEnable);
            _audioMixer.SetFloat(MixerParam.MusicVolume, soundValue);
        }

        public void ApplySFX()
        {
            float soundValue = GetSoundValue(_saveData.IsSFXEnable);
            _audioMixer.SetFloat(MixerParam.SFXVolume, soundValue);
        }

        private float GetSoundValue(bool isEnable)
        {
            return isEnable ? _setting.EnableSoundValue : _setting.DisableSoundValue;
        }
    }
}
