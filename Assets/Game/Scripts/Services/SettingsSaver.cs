using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class SettingsSaver
    {
        private readonly SaveData _saveData;
        private readonly SettingApplier _settingApplier;

        public SettingsSaver(SaveData saveData, SettingApplier settingApplier)
        {
            _saveData = saveData.ThrowIfNull();
            _settingApplier = settingApplier.ThrowIfNull();
        }

        public void SaveMusic(bool isEnable)
        {
            _saveData.Saves.IsMusicEnable = isEnable;

            _saveData.MarkDirty();
            _settingApplier.ApplyMusic();
        }

        public void SaveSFX(bool isEnable)
        {
            _saveData.Saves.IsSFXEnable = isEnable;

            _saveData.MarkDirty();
            _settingApplier.ApplySFX();
        }
    }
}
