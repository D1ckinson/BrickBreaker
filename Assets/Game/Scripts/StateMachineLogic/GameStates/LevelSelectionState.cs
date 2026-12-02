using System;
using Assets.Game.Scripts.Controllers;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Presenters;
using Assets.Game.Scripts.UI.Windows;
using Assets.Game.Scripts.Views;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    [Preserve]
    public class LevelSelectionState : IState, IDisposable
    {
        private readonly SceneLoader _sceneLoader;
        private readonly AudioPlayer _audioPlayer;
        private readonly InputReader _inputReader;
        private readonly NodeClicker _nodeClicker;
        private readonly ProgressSaver _progressSaver;
        private readonly CameraFactory _cameraFactory;
        private readonly WindowProvider _windowProvider;
        private readonly MenuHUDPresenter _menuHUDPresenter;
        private readonly CameraController _cameraController;
        private readonly TransitionRequest _transitionRequest;
        private readonly LevelsGraphViewBuilder _levelsGraphViewBuilder;
        private readonly LevelPreviewWindowPresenter _levelPreviewWindowPresenter;
        private readonly ISaveData _saveData;

        public LevelSelectionState(
            SceneLoader sceneLoader,
            AudioPlayer audioPlayer,
            InputReader inputReader,
            NodeClicker nodeClicker,
            ProgressSaver progressSaver,
            CameraFactory cameraFactory,
            WindowProvider windowProvider,
            MenuHUDPresenter menuHUDPresenter,
            CameraController cameraController,
            TransitionRequest transitionRequest,
            LevelsGraphViewBuilder levelsGraphViewBuilder,
            LevelPreviewWindowPresenter levelPreviewWindowPresenter,
            ISaveData saveData)
        {
            _sceneLoader = sceneLoader.ThrowIfNull();
            _audioPlayer = audioPlayer.ThrowIfNull();
            _inputReader = inputReader.ThrowIfNull();
            _nodeClicker = nodeClicker.ThrowIfNull();
            _progressSaver = progressSaver.ThrowIfNull();
            _cameraFactory = cameraFactory.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            _menuHUDPresenter = menuHUDPresenter.ThrowIfNull();
            _cameraController = cameraController.ThrowIfNull();
            _transitionRequest = transitionRequest.ThrowIfNull();
            _levelsGraphViewBuilder = levelsGraphViewBuilder.ThrowIfNull();
            _levelPreviewWindowPresenter = levelPreviewWindowPresenter.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
        }

        public void Enter()
        {
            _sceneLoader.SceneLoaded += OnSceneLoaded;
            _menuHUDPresenter.BackButtonClicked += _transitionRequest.Request<MenuState>;

            _menuHUDPresenter.TabClosed += _inputReader.Enable;
            _menuHUDPresenter.TabOpened += _inputReader.Disable;

            _audioPlayer.Play(Ambient.LevelSelection);
            _sceneLoader.Load(GameScene.LevelSelection);
        }

        public void Exit()
        {
            Unsubscribe();
            _inputReader.Disable();
            _nodeClicker.Disable();
        }

        public void Dispose()
        {
            Unsubscribe();
        }

        private void OnSceneLoaded()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;

            _levelPreviewWindowPresenter.View(_windowProvider.Get<LevelPreviewWindow>());
            _menuHUDPresenter.View(_windowProvider.Get<MenuHUD>());
            _menuHUDPresenter.ShowBackButton();

            LevelsGraphView graphView = _levelsGraphViewBuilder.Build();

            int levelIndex = _saveData.FirstLockLevelIndex;
            CinemachineCamera camera = _cameraFactory.CreateCamera();
            Vector3 position = graphView.Nodes[levelIndex].transform.position;

            _cameraController.SetCamera(camera, position);
            _nodeClicker.Enable(Camera.main);
            _inputReader.Enable();

            _nodeClicker.NodeClicked += OnNodeClicked;
            _levelPreviewWindowPresenter.PlayPressed += OnPlayPressed;
        }

        private void Unsubscribe()
        {
            _sceneLoader.SceneLoaded -= OnSceneLoaded;
            _nodeClicker.NodeClicked -= OnNodeClicked;
            _levelPreviewWindowPresenter.PlayPressed -= OnPlayPressed;
            _menuHUDPresenter.BackButtonClicked -= _transitionRequest.Request<MenuState>;

            _menuHUDPresenter.TabClosed -= _inputReader.Enable;
            _menuHUDPresenter.TabOpened -= _inputReader.Disable;
        }

        private void OnPlayPressed(int levelIndex)
        {
            _progressSaver.SaveSelectedLevelIndex(levelIndex);
            _transitionRequest.Request<GameState>();
        }

        private void OnNodeClicked(NodeView node)
        {
            _cameraController.MoveTo(node.transform.position);
            _levelPreviewWindowPresenter.View(node);
        }
    }
}
