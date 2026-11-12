using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.GameStates;
using UnityEngine;

namespace Assets.Game.Scripts.Core
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private UIConfig _uiConfig;

        private void Start()
        {
            WindowProvider windowProvider = new(_uiConfig);
            ISaveData saveData = null;

            StateMachine gameStateMachine = new();
            gameStateMachine.Add(new MenuState(gameStateMachine, windowProvider, saveData));
            gameStateMachine.SetState<MenuState>();
        }
    }
}
