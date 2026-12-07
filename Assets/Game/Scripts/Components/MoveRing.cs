using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveRing : MoveComponent
    {
        private const float MinBendAngle = 0.001f;
        private const float ArriveDistance = 0.001f;
        private const float FullCircleRadians = Mathf.PI * 2f;

        [SerializeField][Min(0f)] private float _moveDelay = 1f;
        [SerializeField][Min(0.1f)] private float _bendSpeed = 1f;
        [SerializeField][Min(0.01f)] private float _cubeSize = 1f;

        [SerializeField] private List<Transform> _cubes = new();

        private Vector3[] _initialPositions;
        private Quaternion[] _initialRotations;

        private float _hingeY;
        private float _centerX;
        private float _totalLength;

        private float _delayTimer;
        private float _targetProgress;
        private float _currentProgress;

        private bool _isMoving;
        private bool _goingToRing;

        private void Awake()
        {
            CacheInitialData();
            ApplyBend(0f);
        }

        private void CacheInitialData()
        {
            int count = _cubes.Count;

            if (count == 0)
            {
                return;
            }

            _initialPositions = new Vector3[count];
            _initialRotations = new Quaternion[count];

            float sumY = 0f;
            float minX = float.MaxValue;
            float maxX = float.MinValue;

            for (int i = 0; i < count; i++)
            {
                Vector3 position = _cubes[i].localPosition;
                _initialPositions[i] = position;
                _initialRotations[i] = _cubes[i].localRotation;

                if (minX > position.x)
                {
                    minX = position.x;
                }

                if (position.x > maxX)
                {
                    maxX = position.x;
                }

                sumY += position.y;
            }

            _centerX = (minX + maxX) * 0.5f;
            float averageY = sumY / count;
            float halfSize = _cubeSize * 0.5f;

            _hingeY = averageY + halfSize;
            _totalLength = maxX - minX + _cubeSize;
        }

        public override void EnableMove()
        {
            if (_initialPositions == null || _initialPositions.Length != _cubes.Count)
            {
                CacheInitialData();
            }

            _isMoving = true;
            _goingToRing = true;
            _targetProgress = 1f;
            _currentProgress = 0f;
            _delayTimer = _moveDelay;

            ApplyBend(_currentProgress);
        }

        private void Update()
        {
            if (_isMoving == false)
            {
                return;
            }

            if (_delayTimer > 0f)
            {
                _delayTimer -= Time.deltaTime;

                return;
            }

            _currentProgress = Mathf.MoveTowards(
                _currentProgress,
                _targetProgress,
                _bendSpeed * Time.deltaTime);

            ApplyBend(_currentProgress);

            if (Mathf.Abs(_currentProgress - _targetProgress) > ArriveDistance)
            {
                return;
            }

            _currentProgress = _targetProgress;
            ApplyBend(_currentProgress);
            SwitchTarget();
        }

        private void SwitchTarget()
        {
            _delayTimer = _moveDelay;

            if (_goingToRing)
            {
                _targetProgress = 0f;
                _goingToRing = false;
            }
            else
            {
                _targetProgress = 1f;
                _goingToRing = true;
            }
        }

        private void ApplyBend(float progress)
        {
            int count = _cubes.Count;

            if (count == 0 || _initialPositions == null)
            {
                return;
            }

            float totalAngle = progress * FullCircleRadians;

            if (totalAngle <= MinBendAngle)
            {
                for (int i = 0; i < count; i++)
                {
                    Transform cube = _cubes[i];

                    if (cube != null)
                    {
                        cube.SetLocalPositionAndRotation(_initialPositions[i], _initialRotations[i]);
                    }
                }

                return;
            }

            float innerRadius = _totalLength / totalAngle;
            float ringCenterY = _hingeY + innerRadius;

            for (int i = 0; i < count; i++)
            {
                Transform cube = _cubes[i];

                if (cube == null)
                {
                    continue;
                }

                Vector3 initialPosition = _initialPositions[i];
                Quaternion initialRotation = _initialRotations[i];

                float offsetFromCenter = initialPosition.x - _centerX;
                float currentAngle = offsetFromCenter / _totalLength * totalAngle;

                float radialOffset = _hingeY - initialPosition.y;
                float cubeRadius = innerRadius + radialOffset;

                float x = _centerX + Mathf.Sin(currentAngle) * cubeRadius;
                float y = ringCenterY - Mathf.Cos(currentAngle) * cubeRadius;

                Quaternion bendRotation = Quaternion.Euler(0f, 0f, currentAngle * Mathf.Rad2Deg);

                cube.SetLocalPositionAndRotation(
                    new Vector3(x, y, initialPosition.z),
                    bendRotation * initialRotation);
            }
        }

        private void OnDrawGizmos()
        {
            if (_cubes == null || _cubes.Count == 0)
            {
                return;
            }

            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float sumY = 0f;

            for (int i = 0; i < _cubes.Count; i++)
            {
                if (_cubes[i] == null)
                {
                    continue;
                }

                Vector3 position = Application.isPlaying && _initialPositions != null && _initialPositions.Length == _cubes.Count
                    ? _initialPositions[i]
                    : _cubes[i].localPosition;

                if (minX > position.x)
                {
                    minX = position.x;
                }

                if (position.x > maxX)
                {
                    maxX = position.x;
                }

                sumY += position.y;
            }

            float centerX = (minX + maxX) * 0.5f;
            float averageY = sumY / _cubes.Count;
            float halfSize = _cubeSize * 0.5f;
            float hingeY = averageY + halfSize;
            float totalLength = (maxX - minX) + _cubeSize;
            float innerRadius = totalLength / FullCircleRadians;

            Gizmos.color = Color.red;
            int segments = 36;
            Vector3 prevPoint = Vector3.zero;

            for (int i = 0; i < segments + 1; i++)
            {
                float angle = (float)i / segments * FullCircleRadians;
                Vector3 localPoint = new(
                    centerX + Mathf.Sin(angle) * innerRadius,
                    hingeY + innerRadius - (Mathf.Cos(angle) * innerRadius),
                    0f);
                Vector3 worldPoint = transform.TransformPoint(localPoint);

                if (i != 0)
                {
                    Gizmos.DrawLine(prevPoint, worldPoint);
                }

                prevPoint = worldPoint;
            }

            Gizmos.color = Color.blue;

            for (int i = 0; i < _cubes.Count; i++)
            {
                if (_cubes[i] == null)
                {
                    continue;
                }

                Vector3 initialPosition = Application.isPlaying && _initialPositions != null && _initialPositions.Length == _cubes.Count
                    ? _initialPositions[i]
                    : _cubes[i].localPosition;

                float offsetFromCenter = initialPosition.x - centerX;
                float angle = offsetFromCenter / totalLength * FullCircleRadians;
                float cubeRadius = innerRadius + (hingeY - initialPosition.y);

                Vector3 localCubePosition = new(
                    centerX + Mathf.Sin(angle) * cubeRadius,
                    (hingeY + innerRadius) - Mathf.Cos(angle) * cubeRadius,
                    initialPosition.z);

                Gizmos.DrawSphere(transform.TransformPoint(localCubePosition), 0.12f);
            }
        }
    }
}
