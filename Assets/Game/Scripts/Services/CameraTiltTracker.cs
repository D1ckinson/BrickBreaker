using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class CameraTiltTracker : ILateTickable
    {
        private readonly CameraTiltSettings _settings;

        private Vector3 _pivot;
        private Transform _camera;
        private Transform _paddle;

        private float _currentAngle;
        private float _startPlatformX;
        private Vector3 _offsetFromPivot;
        private Quaternion _startCameraRotation;

        public CameraTiltTracker(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _settings = gameConfig.CameraTiltSettings;
        }

        public void Track(Vector3 pivot, Transform camera, Transform paddle)
        {
            _pivot = pivot;
            _camera = camera.ThrowIfNull();
            _paddle = paddle.ThrowIfNull();

            _currentAngle = 0f;
            _startPlatformX = _paddle.position.x;
            _startCameraRotation = _camera.rotation;
            _offsetFromPivot = _camera.position - _pivot;
        }

        public void LateTick()
        {
            if (_camera == null || _paddle == null)
            {
                return;
            }

            float offset = _paddle.position.x - _startPlatformX;
            float rawAngle = -offset * _settings.Sensitivity;
            float targetAngle = Mathf.Clamp(rawAngle, -_settings.MaxTiltAngle, _settings.MaxTiltAngle);

            _currentAngle = Mathf.Lerp(_currentAngle, targetAngle, _settings.SmoothSpeed * Time.deltaTime);
            Quaternion tiltRotation = Quaternion.Euler(0f, 0f, _currentAngle);

            Vector3 position = _pivot + (tiltRotation * _offsetFromPivot);
            Quaternion rotation = tiltRotation * _startCameraRotation;
            _camera.SetPositionAndRotation(position, rotation);
        }
    }
}
