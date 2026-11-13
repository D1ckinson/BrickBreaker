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
        private readonly MenuWindowPresenter _presenter;
        private readonly TransitionRequest _transitionRequest;

        public MenuState(
            SceneLoader sceneLoader,
            WindowProvider windowProvider,
            MenuWindowPresenter presenter,
            TransitionRequest transitionRequest)
        {
            _transitionRequest = transitionRequest.ThrowIfNull();
            _sceneLoader = sceneLoader.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _presenter = presenter.ThrowIfNull();

            _presenter.PlayButtonClicked += _transitionRequest.Request<MenuState>;
        }

        public void Enter()
        {
            _sceneLoader.SceneLoaded += OnSceneLoaded;
            _sceneLoader.Load(GameScene.Menu);
        }

        public void Exit()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
            _presenter.StopView();
        }

        public void Dispose()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
            _presenter.View(_windowProvider.Get<MenuWindow>());
        }
    }
}
