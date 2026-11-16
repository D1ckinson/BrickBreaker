using System;
using Assets.Game.Scripts.Core;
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
    public class LevelSelectionState : IState, IDisposable
    {
        private readonly SceneLoader _sceneLoader;
        private readonly AudioPlayer _audioPlayer;
        private readonly WindowProvider _windowProvider;
        private readonly MenuHUDPresenter _menuHUDPresenter;
        private readonly CameraController _cameraController;//
        private readonly TransitionRequest _transitionRequest;
        private readonly LevelsGraphViewBuilder _levelsGraphViewBuilder;
        private readonly InputReader _inputReader;//

        public LevelSelectionState(
            SceneLoader sceneLoader,
            AudioPlayer audioPlayer,
            WindowProvider windowProvider,
            MenuHUDPresenter menuHUDPresenter,
            CameraController cameraController,//
            InputReader inputReader,//
            TransitionRequest transitionRequest,
            LevelsGraphViewBuilder levelsGraphViewBuilder)
        {
            _sceneLoader = sceneLoader.ThrowIfNull();
            _audioPlayer = audioPlayer.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _menuHUDPresenter = menuHUDPresenter.ThrowIfNull();
            _cameraController = cameraController.ThrowIfNull();//
            _transitionRequest = transitionRequest.ThrowIfNull();
            _levelsGraphViewBuilder = levelsGraphViewBuilder.ThrowIfNull();
            _inputReader = inputReader;//
        }

        public void Enter()
        {
            _sceneLoader.SceneLoaded += OnSceneLoaded;
            _menuHUDPresenter.BackButtonClicked += _transitionRequest.Request<MenuState>;

            _audioPlayer.Play(Ambient.LevelSelection);
            _sceneLoader.Load(GameScene.LevelSelection);
        }

        public void Exit()
        {
            Unsubscribe();
        }

        public void Dispose()
        {
            Unsubscribe();
        }

        private void OnSceneLoaded()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;

            _menuHUDPresenter.View(_windowProvider.Get<MenuHUD>());
            _menuHUDPresenter.ShowBackButton();

            _levelsGraphViewBuilder.Build();

            var a = new UnityEngine.GameObject().AddComponent<Unity.Cinemachine.CinemachineCamera>();
            var b = a.Lens;
            b.FieldOfView = 60f;
            a.Lens = b;
            _cameraController.SetCamera(a);
            _inputReader.Enable();
        }

        private void Unsubscribe()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
            _menuHUDPresenter.BackButtonClicked -= _transitionRequest.Request<MenuState>;
        }
    }
}
