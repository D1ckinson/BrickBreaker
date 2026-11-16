using System;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Core
{
    [Preserve]
    public class CameraController : ITickable, IDisposable
    {
        private readonly CameraControllerSettings _settings;
        private readonly IReadOnlyInputReader _inputReader;

        private Vector2 _input;
        private Vector3 _velocity;
        private CinemachineCamera _camera;

        public CameraController(GameConfig gameConfig, IReadOnlyInputReader inputReader)
        {
            gameConfig.ThrowIfNull();
            _inputReader = inputReader.ThrowIfNull();
            _settings = gameConfig.CameraControllerSettings;

            _inputReader.Dragging += OnDragging;
        }

        public void SetCamera(CinemachineCamera camera)
        {
            _camera = camera.ThrowIfNull();
        }

        public void Tick()
        {
            if (_camera == null ||
                (_velocity == Vector3.zero && _input == Vector2.zero))
            {
                return;
            }

            Vector3 targetVelocity = new Vector3(_input.x, 0f, _input.y) * _settings.MoveSpeed;

            float smoothingFactor = 1f - Mathf.Exp(-Time.deltaTime / _settings.SmoothTime);
            _velocity = Vector3.Lerp(_velocity, targetVelocity, smoothingFactor);

            if (_velocity.sqrMagnitude < _settings.StopSpeedSquared)
            {
                return;
            }

            Vector3 position = _camera.transform.position + _velocity * Time.deltaTime;
            position.x = position.x.Clamp(_settings.BoundsX);
            position.z = position.z.Clamp(_settings.BoundsZ);
            _camera.transform.position = position;
        }

        public void Dispose()
        {
            if (_inputReader != null)
            {
                _inputReader.Dragging -= OnDragging;
            }
        }

        private void OnDragging(Vector2 delta)
        {
            _input = delta;
        }
    }
}
