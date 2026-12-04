using System;
using Assets.Game.Scripts.Extensions;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public abstract class Cube : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Transform _targetView;

        public event Action Hited;
        public event Action<Cube> Destroyed;

        [field: SerializeField] public bool IsStartPhysicEnabled { get; private set; } = true;

        public bool IsUnbreakable { get; private set; }

        private void OnDestroy()
        {
            Destroyed?.Invoke(this);
        }

        public void Hit()
        {
            if (IsUnbreakable)
            {
                return;
            }

            OnHit();
        }

        public void SetUnbreakable(bool value)
        {
            IsUnbreakable = value;
        }

        public void SetMarked(bool value)
        {
            _targetView.SetActive(value);
        }

        public void EnablePhysic()
        {
            _rigidbody.isKinematic = false;
            _rigidbody.WakeUp();
        }

        protected virtual void OnHit()
        {
        }

        protected void CallHited()
        {
            Hited?.Invoke();
        }
    }
}
