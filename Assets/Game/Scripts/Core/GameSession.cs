using System;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Controllers;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Core
{
    [Preserve]
    public class GameSession : IDisposable
    {
        private readonly Arena _arenaPrefab;
        private readonly InputReader _inputReader;
        private readonly PaddleFactory _paddleFactory;
        private readonly CameraFactory _cameraFactory;
        private readonly PaddleController _paddleController;
        private readonly ISaveData _saveData;
        private readonly IFactory<Ball> _ballFactory;

        private Pool<Ball> _ballPool;
        private int _bricksSmashedCount;

        public GameSession(
            GameConfig gameConfig,
            InputReader inputReader,
            PaddleFactory paddleFactory,
            CameraFactory cameraFactory,
            PaddleController paddleController,
            ISaveData saveData,
            IFactory<Ball> ballFactory)
        {
            gameConfig.ThrowIfNull();

            _inputReader = inputReader.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _cameraFactory = cameraFactory.ThrowIfNull();
            _paddleController = paddleController.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
            _ballFactory = ballFactory.ThrowIfNull();

            _arenaPrefab = gameConfig.Arena;
        }

        public event Action<int> GameOvered;

        public void Start()
        {
            End();

            _bricksSmashedCount = 0;
            _ballPool = new(_ballFactory);

            Ball ball = _ballPool.Get();
            ball.Deactivated += OnDeactivated;

            Arena arena = _arenaPrefab.Instantiate();

            Paddle paddle = _paddleFactory.Create(_saveData.PaddleIndex);
            paddle.SetPosition(arena.PaddlePoint);
            paddle.AttachBall(ball);

            CinemachineCamera camera = _cameraFactory.CreateGameCamera();
            camera.SetPosition(arena.CameraPoint);

            _inputReader.Enable();
            _paddleController.Control(paddle, Camera.main);
        }

        public void End()
        {
            _inputReader.Disable();
            _paddleController.Uncontrol();

            _ballPool?.Dispose();
            _ballPool = null;
        }

        public void OnBrickSmashed()
        {
            _bricksSmashedCount++;
        }

        public void Dispose()
        {
            End();
        }

        private void OnDeactivated(Ball ball)
        {
            ball.Deactivated -= OnDeactivated;

            if (_ballPool == null || _ballPool.ActiveCount > 0)
            {
                return;
            }

            _inputReader.Disable();
            GameOvered?.Invoke(_bricksSmashedCount);
        }
    }
}
