using System;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Presenters;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    public class MenuState : IState
    {
        private readonly StateMachine _stateMachine;
        private readonly WindowProvider _windowProvider;
        private readonly MenuWindowPresenter _presenter;

        public MenuState(
            StateMachine stateMachine,
            WindowProvider windowProvider,
            ISaveData saveData)
        {
            _stateMachine = stateMachine.ThrowIfNull();
            _windowProvider = windowProvider.ThrowIfNull();
            saveData.ThrowIfNull();

            _presenter = new(saveData);
        }

        public void Enter()
        {
            throw new NotImplementedException();
        }

        public void Exit()
        {
            throw new NotImplementedException();
        }
    }
}
