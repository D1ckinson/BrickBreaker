using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MoveLine : MonoBehaviour
    {
        [SerializeField][Min(0.1f)] private float _moveTime = 1f;
        [SerializeField][Min(0.1f)] private float _moveDelay = 1f;

        [SerializeField] private Vector3 _movePoint;

        [SerializeField] private Ease _ease = Ease.InSine;
        [SerializeField] private LoopType _loopType = LoopType.Yoyo;

        private Vector3 _startPoint;
        private Tween _tween;

        private void Awake()
        {
            _startPoint = transform.localPosition;
        }

        private void Start()
        {
            _tween = DOTween.Sequence()
                .AppendInterval(_moveDelay)
                .Append(transform.DOLocalMove(_movePoint, _moveTime).SetEase(_ease))
                .AppendInterval(_moveDelay)
                .Append(transform.DOLocalMove(_startPoint, _moveTime).SetEase(_ease))
                .SetLoops(-1, _loopType);
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }
    }
}
