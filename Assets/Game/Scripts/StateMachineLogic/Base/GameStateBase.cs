using System;
using System.Threading;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Cysharp.Threading.Tasks;

namespace Assets.Game.Scripts.StateMachineLogic.Base
{
    public abstract class GameStateBase : IState, IDisposable
    {
        private readonly SceneLoader _sceneLoader;
        private readonly CancellationTokenSource _tokenSource = new();

        protected GameStateBase(SceneLoader sceneLoader)
        {
            _sceneLoader = sceneLoader.ThrowIfNull();
        }

        public abstract GameScene Scene { get; }

        public void Dispose()
        {
            OnDispose();
        }

        public void Enter()
        {
            OnEnter().Forget();
        }

        public abstract void Exit();

        protected virtual void OnDispose()
        {
        }

        protected abstract void OnEnterSuccesses();

        private async UniTaskVoid OnEnter()
        {
            try
            {
                await _sceneLoader.LoadAsync(Scene, _tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (_tokenSource.IsCancellationRequested == false)
            {
                OnEnterSuccesses();
            }
        }
    }
}
