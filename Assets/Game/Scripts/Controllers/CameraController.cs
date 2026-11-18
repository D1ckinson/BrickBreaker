using System;
using System.Threading;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Controllers
{
    [Preserve]
    public class CameraController : ITickable, IDisposable
    {
        private readonly CancellationTokenSource _tokenSource = new();

        private readonly CameraAnimator _cameraAnimator;
        private readonly CameraControllerSettings _settings;
        private readonly IReadOnlyInputReader _inputReader;

        private Vector2 _input;
        private Vector3 _velocity;
        private CinemachineCamera _camera;

        public CameraController(
            GameConfig gameConfig,
            CameraAnimator cameraAnimator,
            IReadOnlyInputReader inputReader)
        {
            gameConfig.ThrowIfNull();
            _cameraAnimator = cameraAnimator.ThrowIfNull();
            _inputReader = inputReader.ThrowIfNull();

            _settings = gameConfig.CameraControllerSettings;
        }

        public void Tick()
        {
            if (_camera == null ||
                (_velocity == Vector3.zero && _input == Vector2.zero))
            {
                return;
            }

            Vector3 targetVelocity = new Vector3(_input.x, 0f, _input.y) * _settings.MoveSpeed;

            float smooth = 1f - Mathf.Exp(-_settings.DecayRate * Time.deltaTime);
            _velocity = Vector3.Lerp(_velocity, targetVelocity, smooth);

            if (_velocity.sqrMagnitude < _settings.StopSpeedSquared)
            {
                return;
            }

            Vector3 position = _camera.transform.position + (_velocity * Time.deltaTime);
            position.x = position.x.Clamp(_settings.BoundsX);
            position.z = position.z.Clamp(_settings.BoundsZ);

            _camera.transform.position = position;
        }

        public void SetCamera(CinemachineCamera camera, Vector3 position)
        {
            _camera = camera.ThrowIfNull();

            _input = Vector2.zero;
            _velocity = Vector3.zero;

            StartAnimationAsync(position).Forget();
        }

        public void MoveTo(Vector3 position)
        {
            if (_camera == null)
            {
                return;
            }

            _input = Vector2.zero;
            _velocity = Vector3.zero;

            _inputReader.Dragging -= OnDragging;

            MoveToAsync(position).Forget();
        }

        public void Dispose()
        {
            _tokenSource.Cancel();
            _inputReader.Dragging -= OnDragging;
        }

        private void OnDragging(Vector2 delta)
        {
            _input = -delta;
        }

        private async UniTaskVoid StartAnimationAsync(Vector3 position)
        {
            try
            {
                await _cameraAnimator.PlayFlyover(
                    _camera.transform,
                    position,
                    _tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (_tokenSource.IsCancellationRequested)
            {
                return;
            }

            _inputReader.Dragging -= OnDragging;
            _inputReader.Dragging += OnDragging;
        }

        private async UniTaskVoid MoveToAsync(Vector3 position)
        {
            try
            {
                await _cameraAnimator.PlayMoveTo(
                    _camera.transform,
                    position,
                    _tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (_tokenSource.IsCancellationRequested)
            {
                return;
            }

            _inputReader.Dragging -= OnDragging;
            _inputReader.Dragging += OnDragging;
        }
    }
}
