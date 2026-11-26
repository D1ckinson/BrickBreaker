using System;
using UnityEngine;

namespace Assets.Game.Scripts.Services
{
    public sealed class PaddleState
    {
        private int _autoCount;
        private int _blockCount;
        private int _invertCount;

        public event Action Changed;

        public bool IsAuto => _autoCount > 0;
        public bool IsBlocked => _blockCount > 0;
        public bool IsInverted => _invertCount > 0;

        public void AddInvert()
        {
            _invertCount++;
            Changed?.Invoke();
        }

        public void RemoveInvert()
        {
            _invertCount = Mathf.Max(0, _invertCount - 1);
            Changed?.Invoke();
        }

        public void AddBlock()
        {
            _blockCount++;
            Changed?.Invoke();
        }
        public void RemoveBlock()
        {
            _blockCount = Mathf.Max(0, _blockCount - 1);
            Changed?.Invoke();
        }

        public void AddAuto()
        {
            _autoCount++;
            Changed?.Invoke();
        }

        public void RemoveAuto()
        {
            _autoCount = Mathf.Max(0, _autoCount - 1);
            Changed?.Invoke();
        }

        public void Reset()
        {
            _invertCount = 0;
            _blockCount = 0;
            _autoCount = 0;
            Changed?.Invoke();
        }
    }
}
