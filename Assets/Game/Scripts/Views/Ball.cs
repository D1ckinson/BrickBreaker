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

        public void Teleport(Vector3 position)
        {
            _rigidbody.position = position;
            transform.position = position;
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

        public void Steer(Vector3 targetDirection, float strength, float deltaTime)
        {
            Vector3 velocity = _rigidbody.velocity;
            float speed = velocity.magnitude;

            if (speed < 0.01f || targetDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector3 direction = Vector3.Slerp(
                velocity / speed,
                targetDirection.normalized,
                Mathf.Clamp01(strength * deltaTime));

            _rigidbody.velocity = direction * speed;
        }
    }
}
