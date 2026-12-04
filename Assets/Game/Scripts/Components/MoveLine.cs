using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveLine : MoveComponent
    {
        [SerializeField][Min(0.1f)] private float _moveTime = 1f;
        [SerializeField][Min(0.1f)] private float _moveDelay = 1f;

        [SerializeField] private Vector3 _movePoint;

        [SerializeField] private Ease _ease = Ease.InSine;
        [SerializeField] private LoopType _loopType = LoopType.Restart;

        private Vector3 _startPoint;
        private Tween _tween;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            foreach (Transform child in transform)
            {
                foreach (Transform child2 in child)
                {
                    Vector3 position = child2.position;
                    position.y = 0f;
                    Vector3 childPosition = position + Vector3.up;
                    Vector3 movePosition = _movePoint + childPosition;
                    Gizmos.DrawSphere(movePosition, 0.2f);
                    Gizmos.DrawSphere(childPosition, 0.2f);
                    Gizmos.DrawLine(childPosition, movePosition);
                }
            }
        }

        private void Awake()
        {
            _startPoint = transform.localPosition;
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }

        public override void EnableMove()
        {
            _tween = DOTween.Sequence()
                .AppendInterval(_moveDelay)
                .Append(transform.DOLocalMove(_movePoint, _moveTime).SetEase(_ease))
                .AppendInterval(_moveDelay)
                .Append(transform.DOLocalMove(_startPoint, _moveTime).SetEase(_ease))
                .SetLoops(-1, _loopType);
        }
    }
}
