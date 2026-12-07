using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class PaddleMimic : MonoBehaviour
    {
        [SerializeField] private Vector2 _moveBoundsX;
        [SerializeField] private Vector2 _mimicBoundsX;

        private Vector3 _pivot;
        private Paddle _paddle;

        private void OnDrawGizmos()
        {
            Vector3 center1;
            Vector3 center2;
            Vector3 position;

            foreach (Transform transform in transform)
            {
                position = transform.position;
                center1 = new(position.x + _moveBoundsX.x, position.y + 0.5f, position.z);
                center2 = new(position.x + _moveBoundsX.y, position.y + 0.5f, position.z);

                Gizmos.color = Color.black;
                Gizmos.DrawLine(center1, center2);
                Gizmos.DrawSphere(center1, 0.15f);
                Gizmos.DrawSphere(center2, 0.15f);
            }

            position = transform.position;
            center1 = new(position.x + _mimicBoundsX.x, position.y + 0.5f, position.z);
            center2 = new(position.x + _mimicBoundsX.y, position.y + 0.5f, position.z);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(center1, center2);
            Gizmos.DrawSphere(center1, 0.15f);
            Gizmos.DrawSphere(center2, 0.15f);
        }

        private void Awake()
        {
            _pivot = transform.position;
        }

        private void Update()
        {
            if (_paddle == null)
            {
                return;
            }

            Vector3 paddlePosition = _paddle.transform.position;
            Vector3 difference = paddlePosition - _pivot;

            float differenceX = difference.x;
            float paddleHalfSize = _paddle.HalfSize;

            float minBound = (_mimicBoundsX.x + paddleHalfSize).ClampMax(0f);
            float maxBound = (_mimicBoundsX.y - paddleHalfSize).ClampMin(0f);

            float progress = Mathf.InverseLerp(minBound, maxBound, differenceX);
            float positionX = Mathf.Lerp(_moveBoundsX.x, _moveBoundsX.y, progress);

            Vector3 position = transform.position;
            transform.position = new(positionX, position.y, position.z);
        }

        public void Mimic(Paddle paddle)
        {
            _paddle = paddle.ThrowIfNull();
        }
    }
}
