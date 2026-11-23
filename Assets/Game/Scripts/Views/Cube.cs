using System;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public abstract class Cube : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;

        public event Action Hited;
        public event Action<Cube> Destroyed;

        private void OnDestroy()
        {
            Destroyed?.Invoke(this);
        }

        public abstract void Hit();

        public void EnablePhysic()
        {
            _rigidbody.isKinematic = false;
        }

        protected void CallHited()
        {
            Hited?.Invoke();
        }
    }
}
