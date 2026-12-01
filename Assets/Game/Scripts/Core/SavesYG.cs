using Assets.Game.Scripts.Data;

namespace YG
{
    public partial class SavesYG
    {
        public int BallIndex;
        public int MoneyCount;
        public int PaddleIndex;
        public int BricksSmashCount;
        public int SelectedLevelIndex;

        public bool IsSFXEnable = true;
        public bool IsMusicEnable = true;
        public bool IsFirstLaunch = true;

        public bool[] IsBallUnlock;
        public bool[] IsPaddleUnlock;
        public LevelData[] LevelData;
    }
}
