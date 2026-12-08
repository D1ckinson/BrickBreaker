using System.Collections.Generic;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveRadialSpeed : MoveComponent
    {
        [SerializeField][Min(0f)] private float _rotateDelay = 1f;
        [SerializeField][Min(0.1f)] private float _rotateSpeed = 90f;

        [SerializeField] private bool _returnToStart = true;
        [SerializeField] private bool _useCustomStartRotation;

        [SerializeField] private Vector3 _startRotation;
        [SerializeField] private List<Vector3> _rotateAngles = new();

        private bool _isMoving;
        private int _targetIndex;
        private float _delayTimer;

        private void Awake()
        {
            if (_useCustomStartRotation == false)
            {
                _startRotation = transform.localEulerAngles;
            }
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

            Vector3 targetEuler = _targetIndex < 0 ? _startRotation : _rotateAngles[_targetIndex];
            Quaternion targetRot = Quaternion.Euler(targetEuler);

            float step = _rotateSpeed * Time.deltaTime;
            float angleToTarget = Quaternion.Angle(transform.localRotation, targetRot);

            if (angleToTarget <= step)
            {
                transform.localRotation = targetRot;
                AdvanceTarget();
            }
            else
            {
                transform.localRotation = Quaternion.RotateTowards(
                    transform.localRotation,
                    targetRot,
                    step);
            }
        }

        public override void EnableMove()
        {
            if (_rotateAngles == null || _rotateAngles.Count == 0)
            {
                return;
            }

            _isMoving = true;
            _delayTimer = _rotateDelay;
            _targetIndex = _useCustomStartRotation ? -1 : 0;
        }

        private void AdvanceTarget()
        {
            _delayTimer = _rotateDelay;

            if (_targetIndex < 0)
            {
                _targetIndex = 0;

                return;
            }

            _targetIndex++;

            if (_targetIndex >= _rotateAngles.Count)
            {
                _targetIndex = _returnToStart ? -1 : 0;
            }
        }

        private void OnDrawGizmos()
        {
            if (_rotateAngles == null || _rotateAngles.Count == 0)
            {
                return;
            }

            transform.GetPositionAndRotation(out Vector3 pivot, out Quaternion currentWorldRot);
            Quaternion parentRot = transform.parent != null ? transform.parent.rotation : Quaternion.identity;

            Vector3 startLocalEuler = _useCustomStartRotation ? _startRotation : transform.localEulerAngles;
            Quaternion startWorldRot = parentRot * Quaternion.Euler(startLocalEuler);

            var rotations = new List<Quaternion> { startWorldRot };

            foreach (var angle in _rotateAngles)
            {
                rotations.Add(parentRot * Quaternion.Euler(angle));
            }

            if (_returnToStart)
            {
                rotations.Add(startWorldRot);
            }

            const int segments = 24;

            foreach (Transform child in transform)
            {
                foreach (Transform child2 in child)
                {
                    Vector3 worldOffset = child2.position - pivot;
                    Vector3 localOffset = Quaternion.Inverse(currentWorldRot) * worldOffset;

                    Gizmos.color = Color.red;

                    for (int i = 0; i < rotations.Count - 1; i++)
                        DrawArc(pivot, localOffset, rotations[i], rotations[i + 1], segments);

                    foreach (var rot in rotations)
                    {
                        Vector3 pos = pivot + rot * localOffset;
                        pos.y = 1f;
                        Gizmos.DrawSphere(pos, 0.2f);
                    }
                }
            }

            static void DrawArc(Vector3 pivot, Vector3 localOffset, Quaternion from, Quaternion to, int segments)
            {
                Quaternion delta = Quaternion.Inverse(from) * to;

                Vector3 prevPoint = pivot + from * localOffset;
                prevPoint.y = 1f;

                for (int i = 1; i <= segments; i++)
                {
                    float t = (float)i / segments;
                    Quaternion stepRot = from * Quaternion.Slerp(Quaternion.identity, delta, t);

                    Vector3 nextPoint = pivot + stepRot * localOffset;
                    nextPoint.y = 1f;

                    Gizmos.DrawLine(prevPoint, nextPoint);
                    prevPoint = nextPoint;
                }
            }
        }
    }
}
