using System;
using System.Threading;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Presenters;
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
        private readonly ProgressSaver _progressSaver;
        private readonly WindowProvider _windowProvider;
        private readonly GameHUDPresenter _gameHUDPresenter;
        private readonly TransitionRequest _transitionRequest;

        public GameState(
            GameSession gameSession,
            SceneLoader sceneLoader,
            ProgressSaver progressSaver,
            WindowProvider windowProvider,
            GameHUDPresenter gameHUDPresenter,
            TransitionRequest transitionRequest)
        {
            _gameSession = gameSession.ThrowIfNull();
            _sceneLoader = sceneLoader.ThrowIfNull();
            _progressSaver = progressSaver.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _gameHUDPresenter = gameHUDPresenter.ThrowIfNull();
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

            Unsubscribe();

            _gameSession.GameWin += OnGameWin;
            _gameSession.GameOver += OnGameOver;
            _gameSession.BrickSmashed += _gameHUDPresenter.Update;

            _gameSession.Start();
            _gameHUDPresenter.View(_windowProvider.Get<GameHUD>());
        }

        public void Exit()
        {
            if (_windowProvider.TryGet(out GameOverWindow gameOverWindow))
            {
                Unsubscribe(gameOverWindow);
            }

            Unsubscribe();
            _gameHUDPresenter.StopView();
            _gameSession.End();
        }

        public void Dispose()
        {
            if (_windowProvider.TryGet(out GameOverWindow gameOverWindow))
            {
                Unsubscribe(gameOverWindow);
            }

            if (_windowProvider.TryGet(out GameWinWindow gameWinWindow))
            {
                Unsubscribe(gameWinWindow);
            }

            Unsubscribe();
            _tokenSource.Cancel();
        }

        private void OnGameOver(int bricksSmashedCount, int earnedMoney)
        {
            GameOverWindow gameOverWindow = _windowProvider.Get<GameOverWindow>();
            gameOverWindow.BricksSmashedText.SetText(bricksSmashedCount);

            Unsubscribe(gameOverWindow);

            // earnedMoney — когда добавишь AddMoney в ProgressSaver:
            // _progressSaver.AddMoney(earnedMoney);

            gameOverWindow.ExitButton.Subscribe(OnExitButtonClick);
            gameOverWindow.RestartButton.Subscribe(OnRestartButtonClick);
        }

        private void OnGameWin(int bricksSmashedCount, int earnedMoney)
        {
            _gameSession.End();
            _progressSaver.CompleteLevel();
            _progressSaver.AddSmashedBricksCount(bricksSmashedCount);

            GameWinWindow gameWinWindow = _windowProvider.Get<GameWinWindow>();
            gameWinWindow.BricksSmashedText.SetText(bricksSmashedCount);

            // earnedMoney — когда добавишь AddMoney в ProgressSaver:
            // _progressSaver.AddMoney(earnedMoney);

            Unsubscribe(gameWinWindow);

            gameWinWindow.RestartButton.Subscribe(OnRestartButtonClick);
            gameWinWindow.ContinueButton.Subscribe(OnContinueButtonClick);
        }

        private void OnExitButtonClick()
        {
            _transitionRequest.Request<MenuState>();
        }

        private void OnRestartButtonClick()
        {
            OnEnter().Forget();
        }

        private void OnContinueButtonClick()
        {
            _transitionRequest.Request<LevelSelectionState>();
        }

        private void Unsubscribe()
        {
            _gameSession.GameWin -= OnGameWin;
            _gameSession.GameOver -= OnGameOver;
            _gameSession.BrickSmashed -= _gameHUDPresenter.Update;
        }

        private void Unsubscribe(GameOverWindow gameOverWindow)
        {
            gameOverWindow.ExitButton.Unsubscribe(OnExitButtonClick);
            gameOverWindow.RestartButton.Unsubscribe(OnRestartButtonClick);
        }

        private void Unsubscribe(GameWinWindow gameWinWindow)
        {
            gameWinWindow.RestartButton.Unsubscribe(OnRestartButtonClick);
            gameWinWindow.ContinueButton.Unsubscribe(OnContinueButtonClick);
        }
    }
}
