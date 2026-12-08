using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.Components
{
    public class Pulsator : MoveComponent
    {
        [SerializeField][Min(0)] private int _pulseCount = 2;
        [SerializeField][Min(0f)] private float _delay = 1f;
        [SerializeField][Min(0f)] private float _pulseDuration = 1f;
        [SerializeField][Range(0f, 1f)] private float _pickPercent = 0.5f;

        [SerializeField] private Vector2 _pulseHeight;
        [SerializeField] private Transform[] _items = Array.Empty<Transform>();

        private bool _isEnable;
        private float _pulseRange;
        private CancellationTokenSource _tokenSource;

        private void Awake()
        {
            _pulseRange = 0f;

            if (_items == null)
            {
                return;
            }

            foreach (Transform item in _items)
            {
                if (item == null)
                {
                    continue;
                }

                _pulseRange = Mathf.Max(
                    _pulseRange,
                    Vector3.Distance(item.position, transform.position));
            }
        }

        private void OnDestroy()
        {
            _tokenSource?.Cancel();
            _tokenSource = null;

            if (_items == null)
            {
                return;
            }

            foreach (Transform item in _items)
            {
                if (item != null)
                {
                    item.DOKill();
                }
            }
        }

        public override void EnableMove()
        {
            if (_isEnable)
            {
                return;
            }

            _isEnable = true;

            _tokenSource = new CancellationTokenSource();
            RunAsync(_tokenSource.Token).Forget();
        }

        private async UniTaskVoid RunAsync(CancellationToken token)
        {
            try
            {
                while (token.IsCancellationRequested == false)
                {
                    for (int i = 0; i < _pulseCount; i++)
                    {
                        Pulse();

                        await UniTask.Delay(TimeSpan.FromSeconds(_pulseDuration),
                            cancellationToken: token);
                    }

                    await UniTask.Delay(TimeSpan.FromSeconds(_delay),
                        cancellationToken: token);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void Pulse()
        {
            if (_items == null)
            {
                return;
            }

            List<Transform> active = new(_items.Length);

            for (int i = 0; i < _items.Length; i++)
            {
                Transform item = _items[i];

                if (item != null)
                {
                    active.Add(item);
                }
            }

            if (active.Count == 0)
            {
                return;
            }

            for (int i = 0; i < active.Count; i++)
            {
                int j = Random.Range(i, active.Count);
                (active[i], active[j]) = (active[j], active[i]);
            }

            int count = Mathf.RoundToInt(active.Count * _pickPercent);
            float half = _pulseDuration * 0.5f;

            for (int i = 0; i < count; i++)
            {
                Transform item = active[i];

                if (item == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(item.position, transform.position);
                float progress = Mathf.InverseLerp(_pulseRange, 0f, distance);
                float height = Mathf.Lerp(_pulseHeight.x, _pulseHeight.y, progress);

                item.DOKill();

                DOTween.Sequence()
                    .Append(item.DOMoveY(height, half).SetEase(Ease.OutQuad))
                    .Append(item.DOMoveY(0f, half).SetEase(Ease.InQuad))
                    .SetLink(item.gameObject);
            }
        }
    }
}
