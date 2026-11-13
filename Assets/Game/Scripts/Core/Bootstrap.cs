using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.GameStates;
using Assets.Game.Scripts.UI.Presenters;
using UnityEngine;

namespace Assets.Game.Scripts.Core
{
    public class Bootstrap : MonoBehaviour
    {
        private readonly List<IDisposable> _disposables = new();

        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private UIConfig _uiConfig;

        private void Start()
        {
            DontDestroyOnLoad(gameObject);

            SaveData saveData = new();
            SceneLoader sceneLoader = new();
            TransitionRequest transitionRequest = new();
            WindowProvider windowProvider = new(_uiConfig);

            MenuHUDPresenter hudPresenter = new(saveData);
            MenuWindowPresenter menuPresenter = new(saveData);

            StateMachine gameStateMachine = new(transitionRequest);
            gameStateMachine.Add(new MenuState(
                    sceneLoader,
                    windowProvider,
                    hudPresenter,
                    menuPresenter,
                    transitionRequest))
                .SetState<MenuState>();

            _disposables.Add(sceneLoader);
            _disposables.Add(menuPresenter);
            _disposables.Add(gameStateMachine);
        }

        private void OnDestroy()
        {
            _disposables.ForEach(disposable => disposable.Dispose());
        }
    }
}
