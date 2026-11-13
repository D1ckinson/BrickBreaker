using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.GameStates;
using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Core
{
    [Preserve]
    public class GameLauncher : IStartable
    {
        private readonly StateMachine _stateMachine;

        private readonly MenuState _menuState;

        public GameLauncher(StateMachine stateMachine, MenuState menuState)
        {
            _stateMachine = stateMachine.ThrowIfNull();

            _menuState = menuState.ThrowIfNull();
        }

        public void Start()
        {
            _stateMachine
                .Add(_menuState)
                .SetState<MenuState>();
        }
    }
}