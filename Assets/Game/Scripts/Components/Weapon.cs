using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField][Min(0f)] private float _fireInterval = 0.5f;
        [SerializeField] private Transform _leftFirePoint;
        [SerializeField] private Transform _rightFirePoint;
        [SerializeField] private Bullet _bulletPrefab;

        private bool _fireLeft;
        private float _shootTime;

        private Pool<Bullet> _pool;

        private void Awake()
        {
            _pool = new(new BulletFactory(_bulletPrefab));
            enabled = false;
        }

        private void OnEnable()
        {
            _fireLeft = true;
            _shootTime = Time.time;
        }

        private void Update()
        {
            float time = Time.time;

            if (time < _shootTime)
            {
                return;
            }

            _shootTime = time + _fireInterval;
            Transform point = _fireLeft ? _leftFirePoint : _rightFirePoint;
            _fireLeft = _fireLeft == false;

            _pool.Get().SetPosition(point);
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
        }

        private class BulletFactory : IFactory<Bullet>
        {
            private readonly Bullet _bulletPrefab;

            public BulletFactory(Bullet bulletPrefab)
            {
                _bulletPrefab = bulletPrefab;
            }

            public Bullet Create()
            {
                return _bulletPrefab.Instantiate();
            }
        }
    }
}
