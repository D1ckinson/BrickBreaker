using System;
using System.Threading;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Controllers;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    [Preserve]
    public class GameState : IState, IDisposable
    {
        private readonly CancellationTokenSource _tokenSource = new();

        private readonly GameConfig _gameConfig;
        private readonly SceneLoader _sceneLoader;
        private readonly InputReader _inputReader;
        private readonly BallFactory _ballFactory;
        private readonly PaddleFactory _paddleFactory;
        private readonly CameraFactory _cameraFactory;
        private readonly PaddleController _paddleController;
        private readonly ISaveData _saveData;

        public GameState(
            GameConfig gameConfig,
            SceneLoader sceneLoader,
            InputReader inputReader,
            BallFactory ballFactory,
            PaddleFactory paddleFactory,
            CameraFactory cameraFactory,
            PaddleController paddleController,
            ISaveData saveData)
        {
            _gameConfig = gameConfig.ThrowIfNull();
            _sceneLoader = sceneLoader.ThrowIfNull();
            _inputReader = inputReader.ThrowIfNull();
            _ballFactory = ballFactory.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _cameraFactory = cameraFactory.ThrowIfNull();
            _paddleController = paddleController.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
        }

        public void Enter()
        {
            OnEnter().Forget();
        }

        public async UniTaskVoid OnEnter()
        {
            try
            {
                await _sceneLoader.LoadAsync(GameScene.Game, _tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (_tokenSource.IsCancellationRequested)
            {
                return;
            }

            Arena arena = _gameConfig.Arena.Instantiate();
            Ball ball = _ballFactory.Create(_saveData.BallIndex);

            Paddle paddle = _paddleFactory.Create(_saveData.PaddleIndex);
            paddle.SetPosition(arena.PaddlePoint);
            paddle.AttachBall(ball);

            CinemachineCamera camera = _cameraFactory.CreateGameCamera();
            camera.SetPosition(arena.CameraPoint);

            _inputReader.Enable();
            _paddleController.Control(paddle, Camera.main);
        }

        public void Exit()
        {
        }

        public void Dispose()
        {
            _tokenSource.Cancel();
        }
    }
}
