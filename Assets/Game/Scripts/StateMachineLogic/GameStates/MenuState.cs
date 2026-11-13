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
        private readonly WindowProvider _windowProvider;
        private readonly MenuHUDPresenter _hudPresenter;
        private readonly MenuWindowPresenter _menuPresenter;
        private readonly TransitionRequest _transitionRequest;

        public MenuState(
            SceneLoader sceneLoader,
            WindowProvider windowProvider,
            MenuHUDPresenter hudPresenter,
            MenuWindowPresenter menuPresenter,
            TransitionRequest transitionRequest)
        {
            _sceneLoader = sceneLoader.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _hudPresenter = hudPresenter.ThrowIfNull();
            _menuPresenter = menuPresenter.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();

            _menuPresenter.PlayButtonClicked += _transitionRequest.Request<MenuState>;
        }

        public void Enter()
        {
            _sceneLoader.SceneLoaded += OnSceneLoaded;
            _sceneLoader.Load(GameScene.Menu);
        }

        public void Exit()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;

            _hudPresenter.StopView();
            _menuPresenter.StopView();
        }

        public void Dispose()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;

            _hudPresenter.View(_windowProvider.Get<MenuHUD>());
            _menuPresenter.View(_windowProvider.Get<MenuWindow>());
            _hudPresenter.HideBackButton();
        }
    }
}
