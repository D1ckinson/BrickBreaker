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
using Assets.Game.Scripts.UI.Windows;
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

        private readonly Pool<Ball> _ballPool;
        private readonly GameConfig _gameConfig;
        private readonly SceneLoader _sceneLoader;
        private readonly InputReader _inputReader;
        private readonly PaddleFactory _paddleFactory;
        private readonly CameraFactory _cameraFactory;
        private readonly WindowProvider _windowProvider;
        private readonly PaddleController _paddleController;
        private readonly TransitionRequest _transitionRequest;
        private readonly ISaveData _saveData;

        private int _bricksSmashedCount = 0;

        public GameState(
            Pool<Ball> ballPool,
            GameConfig gameConfig,
            SceneLoader sceneLoader,
            InputReader inputReader,
            PaddleFactory paddleFactory,
            CameraFactory cameraFactory,
            WindowProvider windowProvider,
            PaddleController paddleController,
            TransitionRequest transitionRequest,
            ISaveData saveData)
        {
            _ballPool = ballPool.ThrowIfNull();
            _gameConfig = gameConfig.ThrowIfNull();
            _sceneLoader = sceneLoader.ThrowIfNull();
            _inputReader = inputReader.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _cameraFactory = cameraFactory.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _paddleController = paddleController.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();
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

            _bricksSmashedCount = 0;

            Ball ball = _ballPool.Get();
            ball.Deactivated += OnDeactivated;
            Arena arena = _gameConfig.Arena.Instantiate();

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
            if (_windowProvider.TryGet(out GameOverWindow window))
            {
                window.ExitButton.Unsubscribe(OnExitButtonClick);
                window.RestartButton.Unsubscribe(OnRestartButtonClick);
            }

            _paddleController.Uncontrol();
        }

        public void Dispose()
        {
            _tokenSource.Cancel();

            if (_windowProvider.TryGet(out GameOverWindow window))
            {
                window.ExitButton.Unsubscribe(OnExitButtonClick);
                window.RestartButton.Unsubscribe(OnRestartButtonClick);
            }
        }

        private void OnDeactivated(Ball _)
        {
            if (_ballPool.ActiveCount > 0)
            {
                return;
            }

            _inputReader.Disable();

            GameOverWindow gameOverWindow = _windowProvider.Get<GameOverWindow>();
            gameOverWindow.BricksSmashedText.SetText(_bricksSmashedCount);

            gameOverWindow.ExitButton.Unsubscribe(OnExitButtonClick);
            gameOverWindow.RestartButton.Unsubscribe(OnRestartButtonClick);

            gameOverWindow.ExitButton.Subscribe(OnExitButtonClick);
            gameOverWindow.RestartButton.Subscribe(OnRestartButtonClick);
        }

        private void OnExitButtonClick()
        {
            _transitionRequest.Request<MenuState>();
        }

        private void OnRestartButtonClick()
        {
            OnEnter().Forget();
        }
    }
}
