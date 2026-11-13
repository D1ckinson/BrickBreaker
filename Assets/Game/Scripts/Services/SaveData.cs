using Assets.Game.Scripts.Core;
using YG;

namespace Assets.Game.Scripts.Services
{
    public class SaveData : ISaveData
    {
        private readonly SavesYG _saves;

        public SaveData()
        {
            _saves = YG2.saves;
        }

        public int MoneyCount => _saves.MoneyCount;
        public int BricksSmashCount => _saves.BricksSmashCount;
    }
}
