using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Tools;

namespace Assets.Game.Scripts.StateMachineLogic.Base
{
    public class StateMachine
    {
        private readonly Dictionary<Type, IState> _states = new();

        private IState _state;

        public StateMachine Add(IState state)
        {
            state.ThrowIfNull();
            Type type = state.GetType();

            _states.ContainsKey(type).ThrowIfTrue();
            _states[type] = state;

            return this;
        }

        public void SetState<T>()
            where T : IState
        {
            IState state = _states[typeof(T)];

            if (_state == state)
            {
                return;
            }

            _state?.Exit();
            _state = state;
            _state.Enter();
        }
    }
}
