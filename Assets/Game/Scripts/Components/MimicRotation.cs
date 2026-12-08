using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MimicRotation : PaddleMimic
    {
        [SerializeField] private Vector2 _rotateBounds;
        [SerializeField] private Vector2 _mimicBoundsX;

        private Quaternion _pivotRotation;

        private void OnDrawGizmos()
        {
            Vector3 position = transform.position;
            Vector3 center1 = new(position.x + _mimicBoundsX.x, position.y + 0.5f, position.z);
            Vector3 center2 = new(position.x + _mimicBoundsX.y, position.y + 0.5f, position.z);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(center1, center2);
            Gizmos.DrawSphere(center1, 0.15f);
            Gizmos.DrawSphere(center2, 0.15f);

            Gizmos.color = Color.black;
            DrawAngleGizmo(_rotateBounds.x);
            DrawAngleGizmo(_rotateBounds.y);
        }

        private void DrawAngleGizmo(float angle)
        {
            Vector3 position = transform.position;
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

            Gizmos.DrawLine(position, position + direction);
            Gizmos.DrawSphere(position + direction, 0.15f);
        }

        private void Awake()
        {
            _pivotRotation = transform.rotation;
        }

        private void Update()
        {
            if (Paddle == null)
            {
                return;
            }

            float differenceX = Paddle.transform.position.x - transform.position.x;
            float paddleHalfSize = Paddle.HalfSize;

            float minBound = (_mimicBoundsX.x + paddleHalfSize).ClampMax(0f);
            float maxBound = (_mimicBoundsX.y - paddleHalfSize).ClampMin(0f);

            float progress = Mathf.InverseLerp(minBound, maxBound, differenceX);
            float angle = Mathf.Lerp(_rotateBounds.x, _rotateBounds.y, progress);

            transform.rotation = _pivotRotation * Quaternion.Euler(0f, angle, 0f);
        }
    }
}
