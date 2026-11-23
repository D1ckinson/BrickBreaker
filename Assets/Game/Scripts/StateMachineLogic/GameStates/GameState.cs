using System;
using System.Threading;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using Cysharp.Threading.Tasks;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    [Preserve]
    public class GameState : IState, IDisposable
    {
        private readonly CancellationTokenSource _tokenSource = new();

        private readonly GameSession _gameSession;
        private readonly SceneLoader _sceneLoader;
        private readonly WindowProvider _windowProvider;
        private readonly TransitionRequest _transitionRequest;

        public GameState(
            GameSession gameSession,
            SceneLoader sceneLoader,
            WindowProvider windowProvider,
            TransitionRequest transitionRequest)
        {
            _gameSession = gameSession.ThrowIfNull();
            _sceneLoader = sceneLoader.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();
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

            _gameSession.GameOvered -= OnGameOvered;
            _gameSession.GameOvered += OnGameOvered;
            _gameSession.Start();
        }

        public void Exit()
        {
            if (_windowProvider.TryGet(out GameOverWindow gameOverWindow))
            {
                Unsubscribe(gameOverWindow);
            }

            _gameSession.GameOvered -= OnGameOvered;
            _gameSession.End();
        }

        public void Dispose()
        {
            if (_windowProvider.TryGet(out GameOverWindow gameOverWindow))
            {
                Unsubscribe(gameOverWindow);
            }

            _tokenSource.Cancel();
            _gameSession.GameOvered -= OnGameOvered;
        }

        private void OnGameOvered(int bricksSmashedCount)
        {
            GameOverWindow gameOverWindow = _windowProvider.Get<GameOverWindow>();
            gameOverWindow.BricksSmashedText.SetText(bricksSmashedCount);

            Unsubscribe(gameOverWindow);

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

        private void Unsubscribe(GameOverWindow gameOverWindow)
        {
            gameOverWindow.ExitButton.Unsubscribe(OnExitButtonClick);
            gameOverWindow.RestartButton.Unsubscribe(OnRestartButtonClick);
        }
    }
}
