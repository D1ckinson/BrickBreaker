using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;
using YG;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class SaveData : ISaveData, ITickable, IDisposable
    {
        private const float SaveInterval = 2f;

        private bool _isDirty;
        private float _timeSinceSave;

        public SaveData()
        {
            Saves = YG2.saves;
            YG2.onPauseGame += OnGamePause;
        }

        public SavesYG Saves { get; }

        public int BallIndex => Saves.BallIndex;
        public int MoneyCount => Saves.MoneyCount;
        public int PaddleIndex => Saves.PaddleIndex;
        public int BricksSmashCount => Saves.BricksSmashCount;
        public int SelectedLevelIndex => Saves.SelectedLevelIndex;
        public int FirstLockLevelIndex => GetFirstLockLevelIndex();

        public bool IsSFXEnable => Saves.IsSFXEnable;
        public bool IsMusicEnable => Saves.IsMusicEnable;

        public IReadOnlyList<bool> IsBallUnlock => Saves.IsBallUnlock;
        public IReadOnlyList<bool> IsPaddleUnlock => Saves.IsPaddleUnlock;
        public IReadOnlyList<IReadOnlyLevelData> LevelData => Saves.LevelData;

        public void Tick()
        {
            if (_isDirty == false)
            {
                _timeSinceSave = 0f;

                return;
            }

            _timeSinceSave += Time.unscaledDeltaTime;

            if (_timeSinceSave >= SaveInterval)
            {
                Save();
            }
        }

        public void MarkDirty()
        {
            _isDirty = true;
        }

        public void Dispose()
        {
            YG2.onPauseGame -= OnGamePause;
        }

        private void Save()
        {
            if (_isDirty == false || YG2.isSDKEnabled == false)
            {
                return;
            }

            _isDirty = false;
            _timeSinceSave = 0f;

            YG2.SaveProgress();
        }

        private void OnGamePause(bool isPaused)
        {
            if (isPaused)
            {
                Save();
            }
        }

        private int GetFirstLockLevelIndex()
        {
            int index = LevelData.IndexOf(data => data.IsCompleted == false);

            return index < 0 ? LevelData.Count - 1 : index;
        }
    }
}
