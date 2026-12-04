using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveRadial : MoveComponent
    {
        [SerializeField][Min(0f)] private float _rotateDelay = 1f;
        [SerializeField][Min(0.1f)] private float _rotateTime = 2f;

        [SerializeField] private Vector3 _rotateAngle = new(0f, 180f, 0f);

        [SerializeField] private Ease _ease = Ease.InOutSine;
        [SerializeField] private LoopType _loopType = LoopType.Restart;

        private Tween _tween;
        private Vector3 _startRotation;

        private void Awake()
        {
            _startRotation = transform.localEulerAngles;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            Vector3 pivot = transform.position;
            Quaternion startRot = Application.isPlaying && transform.parent != null
                ? transform.parent.rotation * Quaternion.Euler(_startRotation)
                : (Application.isPlaying ? Quaternion.Euler(_startRotation) : transform.rotation);

            int segments = 24;

            foreach (Transform child in transform)
            {
                foreach (Transform child2 in child)
                {
                    Vector3 currentOffset = child2.position - pivot;
                    Vector3 baseOffset = Application.isPlaying
                        ? startRot * (Quaternion.Inverse(transform.rotation) * currentOffset)
                        : currentOffset;

                    Vector3 startPos = pivot + baseOffset;
                    startPos.y = 1f;

                    Gizmos.DrawSphere(startPos, 0.2f);
                    Vector3 prevPoint = startPos;

                    for (int i = 1; i <= segments; i++)
                    {
                        float t = (float)i / segments;
                        Quaternion stepRot = Quaternion.Euler(_rotateAngle * t);

                        Vector3 rotatedOffset = transform.parent != null
                            ? transform.parent.rotation * (stepRot * (Quaternion.Inverse(transform.parent.rotation) * baseOffset))
                            : stepRot * baseOffset;

                        Vector3 nextPoint = pivot + rotatedOffset;
                        nextPoint.y = 1f;

                        Gizmos.DrawLine(prevPoint, nextPoint);
                        prevPoint = nextPoint;
                    }

                    Gizmos.DrawSphere(prevPoint, 0.2f);
                }
            }
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }

        public override void EnableMove()
        {
            Vector3 targetRotation = _startRotation + _rotateAngle;

            _tween = DOTween.Sequence()
                .AppendInterval(_rotateDelay)
                .Append(transform.DOLocalRotate(targetRotation, _rotateTime, RotateMode.FastBeyond360).SetEase(_ease))
                .AppendInterval(_rotateDelay)
                .Append(transform.DOLocalRotate(_startRotation, _rotateTime, RotateMode.FastBeyond360).SetEase(_ease))
                .SetLoops(-1, _loopType);
        }
    }
}
