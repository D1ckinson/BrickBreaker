using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.Base
{
    [Preserve]
    public class StateMachine : IDisposable
    {
        private readonly TransitionRequest _transitionRequest;

        public StateMachine(TransitionRequest transitionRequest)
        {
            _transitionRequest = transitionRequest.ThrowIfNull();
            _transitionRequest.TransitionRequested += OnTransitionRequested;
        }

        private readonly List<IDisposable> _disposables = new();
        private readonly Dictionary<Type, IState> _states = new();

        private IState _state;

        public StateMachine Add(IState state)
        {
            state.ThrowIfNull();
            Type type = state.GetType();

            _states.ContainsKey(type).ThrowIfTrue();
            _states[type] = state;

            if (state is IDisposable disposable)
            {
                _disposables.Add(disposable);
            }

            return this;
        }

        public void SetState<T>()
            where T : IState
        {
            OnTransitionRequested(typeof(T));
        }

        public void Dispose()
        {
            _transitionRequest.TransitionRequested -= OnTransitionRequested;

            _state?.Exit();
            _disposables.ForEach(disposable => disposable.Dispose());

            _state = null;
            _states.Clear();
            _disposables.Clear();
        }

        private void OnTransitionRequested(Type type)
        {
            type.ThrowIfNull();

            IState state = _states[type];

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
