using System;

namespace Assets.Game.Scripts.StateMachineLogic.Base
{
    public class TransitionRequest
    {
        public event Action<Type> TransitionRequested;

        public void Request<T>()
            where T : IState
        {
            TransitionRequested?.Invoke(typeof(T));
        }
    }
}
