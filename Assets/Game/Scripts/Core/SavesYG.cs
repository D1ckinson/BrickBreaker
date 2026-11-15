using Assets.Game.Scripts.Core;

namespace YG
{
    public partial class SavesYG
    {
        public int MoneyCount;
        public int BricksSmashCount;

        public bool IsSFXEnable = true;
        public bool IsMusicEnable = true;
        public bool IsFirstLaunch = true;

        public LevelData[] LevelData;
    }
}
