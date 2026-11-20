using System;
using System.Threading;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class CameraAnimator : IDisposable
    {
        private readonly CameraAnimatorSettings _settings;

        private Tween _tween;

        public CameraAnimator(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _settings = gameConfig.CameraAnimatorSettings;
        }

        public UniTask PlayFlyover(
            Transform camera,
            Vector3 startPoint,
            CancellationToken token = default)
        {
            camera.ThrowIfNull();

            Vector3 position = startPoint + _settings.StartOffset;
            Quaternion rotation = Quaternion.Euler(_settings.StartRotation);

            camera.SetPositionAndRotation(position, rotation);

            Ease ease = _settings.Ease;
            float duration = _settings.AnimationDuration;

            _tween?.Kill();
            _tween = DOTween.Sequence()
            .Append(camera.DOMove(
                    startPoint + _settings.EndOffset,
                    duration)
                .SetEase(ease))
            .Join(camera.DORotate(
                    _settings.EndRotation,
                    duration)
                .SetEase(ease))
            .SetLink(camera.gameObject);

            return _tween.ToUniTask(cancellationToken: token);
        }

        public UniTask PlayMoveTo(
            Transform camera,
            Vector3 targetPoint,
            CancellationToken token = default)
        {
            camera.ThrowIfNull();

            Vector3 position = targetPoint + _settings.EndOffset;

            _tween?.Kill();
            _tween = camera.DOMove(position, _settings.AnimationDuration)
                .SetEase(_settings.Ease)
                .SetLink(camera.gameObject);

            return _tween.ToUniTask(cancellationToken: token);
        }

        public void Dispose()
        {
            _tween?.Kill();
        }
    }
}
