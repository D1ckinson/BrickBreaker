using Assets.Game.Scripts.Extensions;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class ExplosionCube : Cube
    {
        [SerializeField][Min(1)] private int _hitCount = 10;
        [SerializeField][Min(0f)] private float _explodeRadius = 2f;
        [SerializeField][Min(0f)] private float _explosionDelay = 2f;

        [SerializeField] private ParticleSystem _wick;
        [SerializeField] private ParticleSystem _explosion;

        private float _explosionTime;

        private bool _hasHit;
        private bool _isExploding;

        private Collider[] _colliders;

        private void Awake()
        {
            _colliders = new Collider[_hitCount];
        }

        private void Update()
        {
            if (_hasHit == false)
            {
                return;
            }

            if (Time.time >= _explosionTime)
            {
                Explode();
            }
        }

        protected override void OnHit()
        {
            CallHited();

            if (_hasHit)
            {
                Explode();
            }

            _hasHit = true;

            _wick.Play();
            _explosionTime = Time.time + _explosionDelay;
        }

        private void Explode()
        {
            if (_isExploding)
            {
                return;
            }

            _isExploding = true;

            _explosion.Play();
            _explosion.SetParent();

            int count = Physics.OverlapSphereNonAlloc(transform.position, _explodeRadius, _colliders);

            for (int i = 0; i < count; i++)
            {
                if (_colliders[i].TryGetComponent(out Cube cube))
                {
                    cube.SetUnbreakable(false);
                    cube.Hit();
                }
            }

            this.DestroyGameObject();
        }
    }
}
