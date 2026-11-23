using System;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class Ball : MonoBehaviour, IPoolable<Ball>
    {
        [SerializeField] private Rigidbody _rigidbody;

        public event Action<Ball> Deactivated;

        private void OnEnable()
        {
            _rigidbody.velocity = Vector3.zero;
        }

        private void OnCollisionEnter(Collision collision)
        {
            collision.ThrowIfNull();

            if (collision.gameObject.TryGetComponent(out Cube cube))
            {
                cube.Hit();
            }
        }

        private void OnDisable()
        {
            Deactivated?.Invoke(this);
        }

        public void DisablePhysic()
        {
            _rigidbody.isKinematic = true;
        }

        public void EnablePhysic()
        {
            _rigidbody.isKinematic = false;
        }

        public void Launch(Vector3 force)
        {
            _rigidbody.velocity = force;
        }
    }
}
