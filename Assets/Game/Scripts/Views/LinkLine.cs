using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    [RequireComponent(typeof(BoxCollider))]
    public class LinkLine : MonoBehaviour
    {
        [SerializeField] private LineRenderer _lineRenderer;
        [SerializeField] private float _lifetime = 5f;

        private float _timer;
        private Transform _ball1;
        private Transform _ball2;
        private BoxCollider _collider;

        private void Awake()
        {
            _collider = GetComponent<BoxCollider>();
            _collider.isTrigger = true;
        }

        public void Initialize(Transform ball1, Transform ball2)
        {
            _ball1 = ball1;
            _ball2 = ball2;
            _timer = _lifetime;
        }

        private void Update()
        {
            if (_ball1 == null || _ball2 == null)
            {
                Destroy(gameObject);

                return;
            }

            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                Destroy(gameObject);

                return;
            }

            Vector3 midPoint = (_ball1.position + _ball2.position) / 2f;
            transform.SetPositionAndRotation(midPoint, Quaternion.LookRotation(_ball2.position - _ball1.position));

            float distance = Vector3.Distance(_ball1.position, _ball2.position);
            transform.localScale = new Vector3(0.5f, 0.5f, distance + 1f);

            if (_lineRenderer != null)
            {
                _lineRenderer.SetPosition(0, _ball1.position);
                _lineRenderer.SetPosition(1, _ball2.position);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Cube cube))
            {
                cube.Hit();
            }
        }
    }
}
