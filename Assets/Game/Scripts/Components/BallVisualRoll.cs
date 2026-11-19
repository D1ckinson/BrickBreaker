using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class BallVisualRoll : MonoBehaviour
    {
        private const float RotateEpsilon = 0.01f;

        [SerializeField] private Transform _model;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private SphereCollider _collider;

        private float _radius;

        private void Awake()
        {
            _radius = _collider.radius;
        }

        private void Update()
        {
            Vector3 velocity = _rigidbody.velocity;
            Vector3 planarVelocity = new(velocity.x, 0f, velocity.z);

            if (planarVelocity.sqrMagnitude < RotateEpsilon)
            {
                return;
            }

            Vector3 rotationAxis = Vector3.Cross(Vector3.up, planarVelocity).normalized;

            float angularSpeedDeg = planarVelocity.magnitude / _radius * Mathf.Rad2Deg;
            float deltaAngle = angularSpeedDeg * Time.deltaTime;

            _model.Rotate(rotationAxis, deltaAngle, Space.World);
        }
    }
}
