using System;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public abstract class Cube : MonoBehaviour
    {
        public event Action<Cube> Destroyed;

        private void OnDestroy()
        {
            Destroyed?.Invoke(this);
        }

        public abstract void Hit();
    }
}
