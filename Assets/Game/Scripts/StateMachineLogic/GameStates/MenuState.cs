using System;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Presenters;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    [Preserve]
    public class MenuState : IState, IDisposable
    {
        private readonly SceneLoader _sceneLoader;
        private readonly AudioPlayer _audioPlayer;
        private readonly WindowProvider _windowProvider;
        private readonly MenuHUDPresenter _menuHUDPresenter;
        private readonly TransitionRequest _transitionRequest;
        private readonly MenuWindowPresenter _menuWindowPresenter;

        public MenuState(
            SceneLoader sceneLoader,
            AudioPlayer audioPlayer,
            WindowProvider windowProvider,
            MenuHUDPresenter menuHUDPresenter,
            TransitionRequest transitionRequest,
            MenuWindowPresenter menuWindowPresenter)
        {
            _sceneLoader = sceneLoader.ThrowIfNull();
            _audioPlayer = audioPlayer.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _menuHUDPresenter = menuHUDPresenter.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();
            _menuWindowPresenter = menuWindowPresenter.ThrowIfNull();
        }

        public void Enter()
        {
            _sceneLoader.SceneLoaded += OnSceneLoaded;
            _menuWindowPresenter.PlayButtonClicked += _transitionRequest.Request<LevelSelectionState>;

            _audioPlayer.Play(Ambient.Menu);
            _sceneLoader.Load(GameScene.Menu);
        }

        public void Exit()
        {
            Unsubscribe();

            _menuHUDPresenter.StopView();
            _menuWindowPresenter.StopView();

        }

        public void Dispose()
        {
            Unsubscribe();
        }

        private void OnSceneLoaded()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;

            _menuHUDPresenter.View(_windowProvider.Get<MenuHUD>());
            _menuWindowPresenter.View(_windowProvider.Get<MenuWindow>());

            _menuHUDPresenter.HideBackButton();
        }

        private void Unsubscribe()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
            _menuWindowPresenter.PlayButtonClicked -= _transitionRequest.Request<LevelSelectionState>;
        }
    }
}
