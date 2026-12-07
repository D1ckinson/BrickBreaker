using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Controllers;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using Cysharp.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Core
{
    [Preserve]
    public class GameSession : IDisposable
    {
        private const int InitialLives = 0;
        private const int InitialMoney = 100;

        private readonly Arena _arenaPrefab;
        private readonly InputReader _inputReader;
        private readonly PaddleState _paddleState;
        private readonly BonusDropService _bonusDrop;
        private readonly EffectContext _effectContext;
        private readonly PaddleFactory _paddleFactory;
        private readonly CameraFactory _cameraFactory;
        private readonly StatsContainer _statsContainer;
        private readonly BallPoolService _ballPoolService;
        private readonly PaddleController _paddleController;
        private readonly ActiveEffectsService _activeEffects;
        private readonly CameraTiltTracker _cameraTiltTracker;
        private readonly ISaveData _saveData;
        private readonly IReadOnlyList<LevelCubes> _levelsPrefabs;

        private int _lives;
        private int _earnedMoney;
        private int _bricksSmashedCount;

        private bool _respawnScheduled;

        private LevelCubes _levelCubes;
        private CancellationTokenSource _tokenSource;

        public GameSession(
            GameConfig gameConfig,
            InputReader inputReader,
            PaddleState paddleState,
            BonusDropService bonusDrop,
            EffectContext effectContext,
            PaddleFactory paddleFactory,
            CameraFactory cameraFactory,
            StatsContainer statsContainer,
            BallPoolService ballPoolService,
            PaddleController paddleController,
            ActiveEffectsService activeEffects,
            CameraTiltTracker cameraTiltTracker,
            ISaveData saveData)
        {
            gameConfig.ThrowIfNull();

            _bonusDrop = bonusDrop.ThrowIfNull();
            _inputReader = inputReader.ThrowIfNull();
            _paddleState = paddleState.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _cameraFactory = cameraFactory.ThrowIfNull();
            _effectContext = effectContext.ThrowIfNull();
            _activeEffects = activeEffects.ThrowIfNull();
            _statsContainer = statsContainer.ThrowIfNull();
            _ballPoolService = ballPoolService.ThrowIfNull();
            _paddleController = paddleController.ThrowIfNull();
            _cameraTiltTracker = cameraTiltTracker.ThrowIfNull();

            _saveData = saveData.ThrowIfNull();

            _arenaPrefab = gameConfig.Arena;
            _levelsPrefabs = gameConfig.LevelCubes;
        }

        public event Action<int> BrickSmashed;
        public event Action<int, int> GameWin;
        public event Action<int, int> GameOver;

        public void Start()
        {
            End();

            _bricksSmashedCount = 0;

            _lives = InitialLives;
            _earnedMoney = InitialMoney;

            _tokenSource = new();
            _ballPoolService.Reset();
            _ballPoolService.BallSpawned += SubscribeBall;

            Arena arena = _arenaPrefab.Instantiate();

            Ball ball = _ballPoolService.Get();
            ball.Deactivated += OnDeactivated;

            Paddle paddle = _paddleFactory.Create(_saveData.PaddleIndex);
            paddle.SetPosition(arena.PaddlePoint);
            paddle.AttachBall(ball);
            _statsContainer.Add(paddle.PassiveData);

            _levelCubes = _levelsPrefabs[_saveData.SelectedLevelIndex].Instantiate(arena.CubesPoint);
            _levelCubes.CubeDestroyed += OnCubeDestroyed;
            _levelCubes.EnableLevel(paddle);

            CinemachineCamera camera = _cameraFactory.CreateGameCamera();
            camera.SetPosition(arena.CameraPoint);

            _effectContext.Arena = arena;
            _effectContext.Camera = camera;
            _effectContext.Paddle = paddle;
            _effectContext.LevelCubes = _levelCubes;
            _effectContext.BallPool = _ballPoolService;
            _effectContext.OnMoneyEarned = AddMoney;
            _effectContext.OnExtraLife = AddExtraLife;

            _activeEffects.CancelAll();
            _bonusDrop.Start(arena, _levelCubes);

            _inputReader.Enable();
            _paddleController.Control(paddle, Camera.main);
            _cameraTiltTracker.Track(Vector3.zero, camera.transform, paddle.transform);
        }

        public void End()
        {
            _bonusDrop.Stop();
            _activeEffects.CancelAll();

            _paddleState.Reset();
            _inputReader.Disable();
            _paddleController.Uncontrol();

            _ballPoolService.BallSpawned -= SubscribeBall;
            _ballPoolService.Dispose();

            _tokenSource?.Cancel();
            _tokenSource = null;

            _effectContext.Camera = null;

            if (_effectContext.Paddle != null)
            {
                _effectContext.Paddle.DestroyGameObject();
            }

            if (_levelCubes != null)
            {
                _levelCubes.CubeDestroyed -= OnCubeDestroyed;
                _levelCubes = null;
            }

            _statsContainer.Reset();
        }

        public void Dispose()
        {
            End();
        }

        private void SubscribeBall(Ball ball)
        {
            ball.Deactivated += OnDeactivated;
        }

        private void OnDeactivated(Ball ball)
        {
            ball.Deactivated -= OnDeactivated;

            if (_ballPoolService == null || _ballPoolService.ActiveCount > 0)
            {
                return;
            }

            _activeEffects.OnBallLost();

            if (_lives > 0)
            {
                _lives--;
                RespawnBallDeferred();

                return;
            }

            float notLoseChance = _statsContainer.Stats[Stat.NotLoseChance];

            if (notLoseChance > 0f && UnityEngine.Random.value < notLoseChance)
            {
                RespawnBallDeferred();

                return;
            }

            _inputReader.Disable();
            GameOver?.Invoke(_bricksSmashedCount, _earnedMoney);
        }

        private void OnCubeDestroyed(Vector3 position)
        {
            _bricksSmashedCount++;
            BrickSmashed?.Invoke(_bricksSmashedCount);

            _bonusDrop.OnCubeDestroyed(position);

            if (_levelCubes.CubesCount == 0)
            {
                GameWin?.Invoke(_bricksSmashedCount, _earnedMoney);
            }
        }

        private void RespawnBall()
        {
            Ball ball = _ballPoolService.Get();
            _effectContext.Paddle.AttachBall(ball);
        }

        private void AddMoney(int amount)
        {
            amount.ThrowIfNegative();

            _earnedMoney += amount;
        }

        private void AddExtraLife()
        {
            _lives++;
        }

        private void RespawnBallDeferred()
        {
            if (_respawnScheduled ||
                _tokenSource == null ||
                _tokenSource.IsCancellationRequested)
            {
                return;
            }

            _respawnScheduled = true;

            RespawnBallDeferredAsync(_tokenSource.Token).Forget();
        }

        private async UniTaskVoid RespawnBallDeferredAsync(CancellationToken token)
        {
            bool canceled = await UniTask
                .Yield(PlayerLoopTiming.Update, token)
                .SuppressCancellationThrow();

            _respawnScheduled = false;

            if (canceled ||
                _ballPoolService == null ||
                _tokenSource == null)
            {
                return;
            }

            RespawnBall();
        }
    }
}
