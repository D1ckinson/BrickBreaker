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
            DontDestroyOnLoad(this);

            SaveData saveData = new();
            SceneLoader sceneLoader = new();
            TransitionRequest transitionRequest = new();
            MenuWindowPresenter presenter = new(saveData);
            WindowProvider windowProvider = new(_uiConfig);

            StateMachine gameStateMachine = new(transitionRequest);
            gameStateMachine.Add(new MenuState(sceneLoader, windowProvider, presenter, transitionRequest));
            gameStateMachine.SetState<MenuState>();

            _disposables.Add(gameStateMachine);
        }

        private void OnDestroy()
        {
            _disposables.ForEach(disposable => disposable.Dispose());
        }
    }
}
