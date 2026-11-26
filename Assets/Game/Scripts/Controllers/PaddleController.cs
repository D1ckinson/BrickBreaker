using System;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Controllers
{
    [Preserve]
    public class PaddleController : IFixedTickable, IDisposable
    {
        private readonly Plane _plane;
        private readonly PaddleState _state;
        private readonly BallPoolService _ballPool;
        private readonly PaddleControllerSettings _settings;

        private readonly IReadOnlyInputReader _inputReader;
        private readonly IReadOnlyStatsContainer _statsContainer;

        private Paddle _paddle;
        private Camera _camera;

        private Vector2 _movePoint;

        public PaddleController(
            PaddleState state,
            GameConfig gameConfig,
            BallPoolService ballPool,
            IReadOnlyInputReader inputReader,
            IReadOnlyStatsContainer statsContainer)
        {
            _state = state.ThrowIfNull();
            _ballPool = ballPool.ThrowIfNull();
            gameConfig.ThrowIfNull();

            _inputReader = inputReader.ThrowIfNull();
            _statsContainer = statsContainer.ThrowIfNull();

            _settings = gameConfig.PaddleControllerSettings;

            _plane = new(Vector3.up, Vector3.zero);
        }

        public void Control(Paddle paddle, Camera camera)
        {
            _paddle = paddle.ThrowIfNull();
            _camera = camera.ThrowIfNull();

            Vector3 position = _paddle.transform.position;
            _movePoint = new(position.x, position.z);

            _inputReader.Click -= OnClick;
            _inputReader.Click += OnClick;

            _inputReader.Hovering -= OnHovering;
            _inputReader.Hovering += OnHovering;
        }

        public void Uncontrol()
        {
            _inputReader.Click -= OnClick;
            _inputReader.Hovering -= OnHovering;

            _paddle = null;
            _camera = null;
        }

        public void FixedTick()
        {
            if (_paddle == null|| _state.IsBlocked)
            {
                return;
            }

            if (_state.IsAuto)
            {
                Ball ball = _ballPool.FirstActive;

                if (ball != null)
                {
                    Vector3 ballPos = ball.transform.position;
                    _movePoint = new Vector2(ballPos.x, ballPos.z);
                }
            }

            Vector2 lockX = new(
                _settings.LockX.x + _paddle.HalfSize,
                _settings.LockX.y - _paddle.HalfSize);

            float positionX = _movePoint.x.Clamp(lockX);
            float positionZ = _movePoint.y.Clamp(_settings.LockZ);

            Rigidbody rigidbody = _paddle.Rigidbody;
            float distanceDelta = _statsContainer.Stats[Stat.PaddleSpeed] * Time.fixedDeltaTime;

            Vector3 targetPosition = new(positionX, rigidbody.position.y, positionZ);
            Vector3 position = Vector3.MoveTowards(rigidbody.position, targetPosition, distanceDelta);

            rigidbody.MovePosition(position);
        }

        public void Dispose()
        {
            Uncontrol();
        }

        private void OnClick(Vector2 _)
        {
            if (_paddle == null)
            {
                return;
            }

            Vector3 launchForce = Vector3.forward * _statsContainer.Stats[Stat.LaunchForce];
            _paddle.LaunchBall(launchForce);
        }

        private void OnHovering(Vector2 point)
        {
            if (_state.IsAuto)
            {
                return;
            }

            Ray ray = _camera.ScreenPointToRay(point);

            if (_plane.Raycast(ray, out float enter) == false)
            {
                return;
            }

            Vector3 hitPoint = ray.GetPoint(enter);
            hitPoint.z += _settings.OffsetZ;

            if (_state.IsInverted)
            {
                float center = (_settings.LockX.x + _settings.LockX.y) * 0.5f;
                hitPoint.x = (2f * center) - hitPoint.x;
            }

            _movePoint = new(hitPoint.x, hitPoint.z);
        }
    }
}
