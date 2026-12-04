using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveLine : MoveComponent
    {
        [SerializeField][Min(0f)] private float _moveDelay = 1f;
        [SerializeField][Min(0.1f)] private float _moveTime = 1f;

        [SerializeField] private Vector3 _movePoint;
        [SerializeField] private Vector3 _startPoint;
        [SerializeField] private bool _useCustomStartPoint;

        [SerializeField] private Ease _ease = Ease.InSine;
        [SerializeField] private LoopType _loopType = LoopType.Restart;

        private Tween _tween;

        private void Awake()
        {
            if (_useCustomStartPoint == false)
            {
                _startPoint = transform.localPosition;
            }
        }

        public override void EnableMove()
        {
            _tween?.Kill();

            if (_useCustomStartPoint)
            {
                _tween = DOTween.Sequence()
                    .AppendInterval(_moveDelay)
                    .Append(transform.DOLocalMove(_startPoint, _moveTime).SetEase(_ease))
                    .OnComplete(StartLoop);
            }
            else
            {
                StartLoop();
            }
        }

        private void StartLoop()
        {
            _tween = DOTween.Sequence()
                .AppendInterval(_moveDelay)
                .Append(transform.DOLocalMove(_movePoint, _moveTime).SetEase(_ease))
                .AppendInterval(_moveDelay)
                .Append(transform.DOLocalMove(_startPoint, _moveTime).SetEase(_ease))
                .SetLoops(-1, _loopType);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            foreach (Transform child in transform)
            {
                foreach (Transform child2 in child)
                {
                    Vector3 childOffset = child2.position - transform.position;
                    Vector3 worldCurrent = child2.position;
                    worldCurrent.y = 1f;

                    Vector3 pointA = _useCustomStartPoint
                        ? (transform.parent != null ? transform.parent.TransformPoint(_startPoint) : _startPoint) + childOffset
                        : worldCurrent;
                    pointA.y = 1f;

                    Vector3 pointB = _useCustomStartPoint
                        ? (transform.parent != null ? transform.parent.TransformPoint(_movePoint) : _movePoint) + childOffset
                        : _movePoint + worldCurrent;
                    pointB.y = 1f;

                    if (_useCustomStartPoint)
                    {
                        Gizmos.color = Color.yellow;
                        Gizmos.DrawSphere(worldCurrent, 0.15f);
                        Gizmos.DrawLine(worldCurrent, pointA);
                    }

                    Gizmos.color = Color.red;
                    Gizmos.DrawSphere(pointA, 0.2f);
                    Gizmos.DrawSphere(pointB, 0.2f);
                    Gizmos.DrawLine(pointA, pointB);
                }
            }
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }
    }
}
