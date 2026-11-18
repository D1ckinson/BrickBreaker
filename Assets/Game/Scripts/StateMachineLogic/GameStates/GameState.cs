using System;
using System.Threading;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using Cysharp.Threading.Tasks;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.StateMachineLogic.GameStates
{
    [Preserve]
    public class GameState : IState, IDisposable
    {
        private readonly CancellationTokenSource _tokenSource = new();

        private readonly SceneLoader _sceneLoader;
        private readonly PaddleFactory _paddleFactory;
        private readonly ISaveData _saveData;

        public GameState(
            SceneLoader sceneLoader,
            PaddleFactory paddleFactory,
            ISaveData saveData)
        {
            _sceneLoader = sceneLoader.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
        }

        public void Enter()
        {
            OnEnter().Forget();
        }

        public async UniTaskVoid OnEnter()
        {
            try
            {
                await _sceneLoader.LoadAsync(GameScene.Game, _tokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (_tokenSource.IsCancellationRequested)
            {
                return;
            }

            Paddle a = _paddleFactory.Create(_saveData.PaddleIndex);
        }

        public void Exit()
        {
        }

        public void Dispose()
        {
            _tokenSource.Cancel();
        }
    }
}
