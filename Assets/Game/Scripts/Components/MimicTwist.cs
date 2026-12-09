using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MimicTwist : PaddleMimic
    {
        [SerializeField] private Vector2 _mimicBoundsX;
        [SerializeField] private Vector2 _twistBounds = new(-90f, 90f);

        private float _maxLocalZ;
        private Transform[] _children;
        private Vector3[] _initialLocalPositions;
        private Quaternion[] _initialLocalRotations;

        private void OnDrawGizmos()
        {
            Vector3 position = transform.position;
            Vector3 center1 = new(position.x + _mimicBoundsX.x, position.y + 0.5f, position.z);
            Vector3 center2 = new(position.x + _mimicBoundsX.x, position.y + 0.5f, position.z);
            center2 = new(position.x + _mimicBoundsX.y, position.y + 0.5f, position.z);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(center1, center2);
            Gizmos.DrawSphere(center1, 0.15f);
            Gizmos.DrawSphere(center2, 0.15f);

            Gizmos.color = Color.cyan;
            DrawTwistCurve(_twistBounds.x);

            Gizmos.color = Color.magenta;
            DrawTwistCurve(_twistBounds.y);

            void DrawTwistCurve(float maxAngle)
            {
                float maxZ = 0.1f;

                foreach (Transform child in transform)
                {
                    if (Mathf.Abs(child.localPosition.z) > maxZ)
                    {
                        maxZ = Mathf.Abs(child.localPosition.z);
                    }
                }

                int steps = 20;
                Vector3 prevPoint = transform.position;

                for (int i = 0; i <= steps; i++)
                {
                    float z = Mathf.Lerp(-maxZ, maxZ, (float)i / steps);
                    float zRatio = z / maxZ;
                    float angle = maxAngle * zRatio;

                    Vector3 localPos = new Vector3(0, 0, z);
                    Vector3 rotatedPos = Quaternion.Euler(0, angle, 0) * localPos;

                    Vector3 currentPoint = transform.TransformPoint(rotatedPos);

                    if (i > 0)
                    {
                        Gizmos.DrawLine(prevPoint, currentPoint);
                    }

                    prevPoint = currentPoint;
                }
            }
        }

        private void Awake()
        {
            int childCount = transform.childCount;
            _children = new Transform[childCount];
            _initialLocalPositions = new Vector3[childCount];
            _initialLocalRotations = new Quaternion[childCount];

            _maxLocalZ = 0f;

            for (int i = 0; i < childCount; i++)
            {
                Transform child = transform.GetChild(i);
                _children[i] = child;
                _initialLocalPositions[i] = child.localPosition;
                _initialLocalRotations[i] = child.localRotation;

                if (Mathf.Abs(child.localPosition.z) > _maxLocalZ)
                {
                    _maxLocalZ = Mathf.Abs(child.localPosition.z);
                }
            }
        }

        private void Update()
        {
            if (Paddle == null || _maxLocalZ == 0f)
            {
                return;
            }

            float differenceX = Paddle.transform.position.x - transform.position.x;
            float paddleHalfSize = Paddle.HalfSize;

            float minBound = (_mimicBoundsX.x + paddleHalfSize).ClampMax(0f);
            float maxBound = (_mimicBoundsX.y - paddleHalfSize).ClampMin(0f);

            float progress = Mathf.InverseLerp(minBound, maxBound, differenceX);
            float currentMaxTwist = Mathf.Lerp(_twistBounds.x, _twistBounds.y, progress);

            for (int i = 0; i < _children.Length; i++)
            {
                Transform transform = _children[i];

                if (transform == null)
                {
                    continue;
                }

                float ratioZ = _initialLocalPositions[i].z / _maxLocalZ;
                float childAngle = currentMaxTwist * ratioZ;

                Quaternion twistRotation = Quaternion.Euler(0f, childAngle, 0f);
                transform.SetLocalPositionAndRotation(
                    twistRotation * _initialLocalPositions[i],
                    _initialLocalRotations[i] * twistRotation);
            }
        }
    }
}
