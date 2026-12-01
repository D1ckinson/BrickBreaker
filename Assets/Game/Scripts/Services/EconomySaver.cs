using System;
using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class EconomySaver
    {
        private readonly SaveData _saveData;

        public EconomySaver(SaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
        }

        public void AddMoney(int money)
        {
            money.ThrowIfNegative();

            _saveData.Saves.MoneyCount += money;

            _saveData.MarkDirty();
        }

        public bool TrySpendMoney(int money)
        {
            money.ThrowIfNegative();

            if (_saveData.Saves.MoneyCount < money)
            {
                return false;
            }

            _saveData.Saves.MoneyCount -= money;
            _saveData.MarkDirty();

            return true;
        }

        public void UnlockBall(int index)
        {
            index.ThrowIfNegative();

            _saveData.Saves.IsBallUnlock[index] = true;

            _saveData.MarkDirty();
        }

        public void UnlockPaddle(int index)
        {
            index.ThrowIfNegative();

            _saveData.Saves.IsPaddleUnlock[index] = true;

            _saveData.MarkDirty();
        }

        public void SetBall(int index)
        {
            _saveData.Saves.BallIndex = index.ThrowIfNegative();
            _saveData.MarkDirty();
        }

        public void SetPaddle(int index)
        {
            _saveData.Saves.PaddleIndex = index.ThrowIfNegative();
            _saveData.MarkDirty();
        }
    }
}
