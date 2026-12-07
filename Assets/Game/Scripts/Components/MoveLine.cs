using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveLine : MoveComponent
    {
        [SerializeField][Min(0f)] private float _moveDelay = 1f;
        [SerializeField][Min(0.1f)] private float _moveTime = 1f;

        [SerializeField] private Vector3 _startPoint;
        [SerializeField] private List<Vector3> _movePoints = new();

        [SerializeField] private bool _useCustomStartPoint;
        [SerializeField] private bool _returnToStart = true;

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

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }

        public override void EnableMove()
        {
            _tween?.Kill();

            if (_movePoints == null || _movePoints.Count == 0)
            {
                return;
            }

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
            Sequence sequence = DOTween.Sequence();

            foreach (Vector3 point in _movePoints)
            {
                sequence.AppendInterval(_moveDelay)
                        .Append(transform.DOLocalMove(point, _moveTime).SetEase(_ease));
            }

            if (_returnToStart)
            {
                sequence.AppendInterval(_moveDelay)
                        .Append(transform.DOLocalMove(_startPoint, _moveTime).SetEase(_ease));
            }

            _tween = sequence.SetLoops(-1, _loopType);
        }

        private void OnDrawGizmos()
        {
            if (_movePoints == null || _movePoints.Count == 0)
            {
                return;
            }

            Vector3 customStartWorld = transform.parent != null
                ? transform.parent.TransformPoint(_startPoint)
                : _startPoint;

            Gizmos.color = Color.red;

            foreach (Transform child in transform)
            {
                foreach (Transform child2 in child)
                {
                    Vector3 childOffset = child2.position - transform.position;
                    Vector3 worldCurrent = child2.position;

                    Vector3 startA = _useCustomStartPoint
                        ? customStartWorld + childOffset
                        : worldCurrent;
                    startA.y += 0.5f;

                    if (_useCustomStartPoint)
                    {
                        Gizmos.color = Color.yellow;
                        Gizmos.DrawSphere(worldCurrent, 0.15f);
                        Gizmos.DrawLine(worldCurrent, startA);
                    }

                    Gizmos.color = Color.red;
                    Gizmos.DrawSphere(startA, 0.2f);

                    Vector3 prev = startA;
                    foreach (var mp in _movePoints)
                    {
                        Vector3 worldPoint = transform.parent != null
                            ? transform.parent.TransformPoint(mp)
                            : mp;

                        Vector3 pointB = _useCustomStartPoint
                            ? worldPoint + childOffset
                            : mp + worldCurrent;
                        pointB.y += 0.5f;

                        Gizmos.DrawSphere(pointB, 0.2f);
                        Gizmos.DrawLine(prev, pointB);
                        prev = pointB;
                    }

                    if (_returnToStart)
                    {
                        Gizmos.DrawLine(prev, startA);
                    }
                }
            }
        }
    }
}
