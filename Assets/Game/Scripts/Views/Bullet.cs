using System;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class Bullet : MonoBehaviour, IPoolable<Bullet>
    {
        [SerializeField][Min(0f)] private float _speed = 10f;
        [SerializeField][Min(0f)] private float _lifetime = 3f;

        private float _disableTime;

        public event Action<Bullet> Deactivated;

        private void OnEnable()
        {
            _disableTime = Time.time + _lifetime;
        }

        private void Update()
        {
            transform.position += _speed * Time.deltaTime * Vector3.forward;

            if (Time.time >= _disableTime)
            {
                this.Disable();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Cube cube))
            {
                cube.Hit();
                this.Disable();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.TryGetComponent(out Cube cube))
            {
                cube.Hit();
                this.Disable();
            }
        }

        private void OnDisable()
        {
            Deactivated?.Invoke(this);
        }
    }
}
