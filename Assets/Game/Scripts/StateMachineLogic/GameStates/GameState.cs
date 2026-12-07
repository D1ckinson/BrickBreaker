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
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    [Preserve]
    public class GameState : IState, IDisposable
    {
        private readonly CancellationTokenSource _tokenSource = new();

        private readonly AudioPlayer _audioPlayer;
        private readonly GameSession _gameSession;
        private readonly SceneLoader _sceneLoader;
        private readonly EconomySaver _economySaver;
        private readonly ProgressSaver _progressSaver;
        private readonly WindowProvider _windowProvider;
        private readonly GameHUDPresenter _gameHUDPresenter;
        private readonly TransitionRequest _transitionRequest;
        private readonly GamePauseWindowPresenter _gamePausePresenter;

        public GameState(
            AudioPlayer audioPlayer,
            GameSession gameSession,
            SceneLoader sceneLoader,
            EconomySaver economySaver,
            ProgressSaver progressSaver,
            WindowProvider windowProvider,
            GameHUDPresenter gameHUDPresenter,
            TransitionRequest transitionRequest,
            GamePauseWindowPresenter gamePausePresenter)
        {
            _audioPlayer = audioPlayer.ThrowIfNull();
            _gameSession = gameSession.ThrowIfNull();
            _sceneLoader = sceneLoader.ThrowIfNull();
            _economySaver = economySaver.ThrowIfNull();
            _progressSaver = progressSaver.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _gameHUDPresenter = gameHUDPresenter.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();
            _gamePausePresenter = gamePausePresenter.ThrowIfNull();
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

            _gamePausePresenter.ContinuePressed += OnContinuePressed;
            _gameHUDPresenter.PauseButtonClicked += OnPauseButtonClicked;
            _gamePausePresenter.ExitPressed += _transitionRequest.Request<MenuState>;

            _gameHUDPresenter.View(_windowProvider.Get<GameHUD>());
            _gamePausePresenter.View(_windowProvider.Get<GamePauseWindow>());

            _gameSession.Start();
            _audioPlayer.Play(Ambient.Game);
        }

        public void Exit()
        {
            Time.timeScale = 1f;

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
            _economySaver.AddMoney(earnedMoney);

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

            Unsubscribe(gameWinWindow);
            _economySaver.AddMoney(earnedMoney);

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

            _gamePausePresenter.ContinuePressed -= OnContinuePressed;
            _gameHUDPresenter.PauseButtonClicked -= OnPauseButtonClicked;
            _gamePausePresenter.ExitPressed -= _transitionRequest.Request<MenuState>;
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

        private void OnPauseButtonClicked()
        {
            Time.timeScale = 0f;

            _gameHUDPresenter.Window.Disable();
            _gamePausePresenter.Window.Enable();
        }

        private void OnContinuePressed()
        {
            Time.timeScale = 1f;

            _gameHUDPresenter.Window.Enable();
            _gamePausePresenter.Window.Disable();
        }
    }
}
