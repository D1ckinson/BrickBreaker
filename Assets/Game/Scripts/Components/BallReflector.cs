using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    [RequireComponent(typeof(Rigidbody))]
    public class BallReflector : MonoBehaviour
    {
        private const float MinDirectionComponent = 0.1f;

        [SerializeField] private Rigidbody _rigidbody;

        private Vector3 _velocity;

        private void Awake()
        {
            if (_rigidbody == null)
            {
                _rigidbody = GetComponent<Rigidbody>();
            }
        }

        private void FixedUpdate()
        {
            if (_rigidbody.velocity.sqrMagnitude > 0.001f)
            {
                _velocity = _rigidbody.velocity;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            collision.ThrowIfNull();

            if (collision.contactCount == 0)
            {
                return;
            }

            Vector3 normal = collision.GetContact(0).normal;

            normal.y = 0f;
            normal.Normalize();

            float speed = _velocity.magnitude;
            Vector3 incomingDirection = _velocity.normalized;

            if (Vector3.Dot(incomingDirection, normal) >= 0f)
            {
                return;
            }

            Vector3 reflectedDirection = Vector3.Reflect(incomingDirection, normal);
            reflectedDirection.y = 0f;

            reflectedDirection = PreventInfiniteBounce(reflectedDirection).normalized;

            _rigidbody.velocity = reflectedDirection * speed;
            _velocity = _rigidbody.velocity;
        }

        private Vector3 PreventInfiniteBounce(Vector3 direction)
        {
            if (Mathf.Abs(direction.x) < MinDirectionComponent)
            {
                direction.x = MinDirectionComponent * (direction.x >= 0 ? 1f : -1f);
            }

            if (Mathf.Abs(direction.z) < MinDirectionComponent)
            {
                direction.z = MinDirectionComponent * (direction.z >= 0 ? 1f : -1f);
            }

            return direction;
        }
    }
}
