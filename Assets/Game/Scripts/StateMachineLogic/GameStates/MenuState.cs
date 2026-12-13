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
    public class MenuState : GameStateBase
    {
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
            : base(sceneLoader)
        {
            _audioPlayer = audioPlayer.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _menuHUDPresenter = menuHUDPresenter.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();
            _menuWindowPresenter = menuWindowPresenter.ThrowIfNull();
        }

        public override GameScene Scene => GameScene.Menu;

        public override void Exit()
        {
            OnDispose();
            _menuHUDPresenter.StopView();
            _menuWindowPresenter.StopView();
        }

        protected override void OnEnterSuccesses()
        {
            _audioPlayer.Play(Ambient.Menu);
            _menuHUDPresenter.View(_windowProvider.Get<MenuHUD>());
            _menuWindowPresenter.View(_windowProvider.Get<MenuWindow>());

            _menuHUDPresenter.HideBackButton();
            _menuWindowPresenter.PlayButtonClicked += _transitionRequest.Request<LevelSelectionState>;
        }

        protected override void OnDispose()
        {
            _menuWindowPresenter.PlayButtonClicked -= _transitionRequest.Request<LevelSelectionState>;
        }
    }
}
