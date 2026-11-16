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

        private Sequence _tween;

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

            camera.position = startPoint + _settings.StartOffset;
            camera.rotation = Quaternion.Euler(_settings.StartRotation);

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
                .SetEase(ease));

            return _tween.ToUniTask(cancellationToken: token);
        }

        public void Dispose()
        {
            _tween?.Kill();
        }
    }
}
