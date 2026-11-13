using System;

namespace Assets.Game.Scripts.StateMachineLogic.Base
{
    public interface IState
    {
        void Enter();

        void Exit();
    }
}
