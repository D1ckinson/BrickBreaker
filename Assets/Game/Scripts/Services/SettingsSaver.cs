using Assets.Game.Scripts.Tools;

namespace Assets.Game.Scripts.Services
{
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
