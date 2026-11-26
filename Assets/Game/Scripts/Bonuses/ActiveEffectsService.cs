using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Presenters;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public sealed class ActiveEffectsService : ITickable, IDisposable
    {
        private readonly BonusConfig _config;
        private readonly LinkLine _linkPrefab;
        private readonly EffectContext _context;
        private readonly PaddleState _paddleState;
        private readonly BonusRandomService _random;
        private readonly BonusDropService _bonusDrop;
        private readonly PaddleFactory _paddleFactory;
        private readonly StatsContainer _statsContainer;
        private readonly GameHUDPresenter _gameHUDPresenter;
        private readonly PaddleControllerSettings _paddleSettings;
        private readonly List<BonusEffect> _active = new();

        public ActiveEffectsService(
            BonusConfig config,
            GameConfig gameConfig,
            EffectContext context,
            PaddleState paddleState,
            BonusRandomService random,
            BonusDropService bonusDrop,
            PaddleFactory paddleFactory,
            StatsContainer statsContainer,
            GameHUDPresenter gameHUDPresenter)
        {
            _config = config.ThrowIfNull();
            _random = random.ThrowIfNull();
            _context = context.ThrowIfNull();
            _bonusDrop = bonusDrop.ThrowIfNull();
            _paddleState = paddleState.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _statsContainer = statsContainer.ThrowIfNull();
            _gameHUDPresenter = gameHUDPresenter.ThrowIfNull();

            gameConfig.ThrowIfNull();
            _paddleSettings = gameConfig.PaddleControllerSettings;
            _linkPrefab = gameConfig.LinkPrefab;
        }

        public event Action Changed;

        public IReadOnlyList<BonusEffect> Active => _active;

        public void Apply(Bonus bonus)
        {
            if (bonus == Bonus.None)
            {
                return;
            }

            BonusSettings settings = _config.Settings[bonus];

            if (TryApplyStat(settings) ||
                TryApplyInstant(bonus, settings))
            {
                return;
            }

            ApplyStateful(bonus, settings);
        }

        public void OnBallLost()
        {
            if (_active.Count == 0)
            {
                return;
            }

            bool changed = false;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                _active[i].OnBallLost();

                if (TryRemoveFinished(i))
                {
                    changed = true;
                }
            }

            if (changed)
            {
                Changed?.Invoke();
            }
        }

        public void CancelAll()
        {
            if (_active.Count == 0)
            {
                return;
            }

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                _active[i].OnCancel();
            }

            _active.Clear();
            Changed?.Invoke();
        }

        public void Tick()
        {
            if (_active.Count == 0)
            {
                return;
            }

            bool changed = false;
            float deltaTime = Time.deltaTime;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                BonusEffect effect = _active[i];

                if (effect.IsTimed)
                {
                    effect.Tick(deltaTime);

                    if (effect.TimeLeft <= 0f)
                    {
                        effect.Finish();
                    }
                }

                if (TryRemoveFinished(i))
                {
                    changed = true;
                }
            }

            if (changed)
            {
                Changed?.Invoke();
            }
        }

        public void Dispose()
        {
            CancelAll();
        }

        private bool TryApplyStat(BonusSettings settings)
        {
            if (settings.Stat == Stat.None ||
                settings.Duration != 0f ||
                settings.FinishOnBallLost)
            {
                return false;
            }

            _statsContainer.Add(settings.Stat, settings.Value);
            Changed?.Invoke();

            return true;
        }

        private bool TryApplyInstant(Bonus bonus, BonusSettings settings)
        {
            switch (bonus)
            {
                case Bonus.Credits10:
                    _context.OnMoneyEarned?.Invoke(10);
                    break;

                case Bonus.Credits100:
                    _context.OnMoneyEarned?.Invoke(100);
                    break;

                case Bonus.OneUp:
                    _context.OnExtraLife?.Invoke();
                    break;

                case Bonus.Reset:
                    _statsContainer.Reset();
                    CancelAll();
                    break;

                case Bonus.ZapBricks:
                    _context.LevelCubes.ReplaceAllToCommon();
                    break;

                case Bonus.MultiBall:
                    SpawnMultiple((int)settings.Value);
                    break;

                case Bonus.EightBalls:
                    SpawnMultiple((int)settings.Value);
                    break;

                case Bonus.BonusTarget:
                    ApplyBonusTarget();
                    break;

                case Bonus.FallingCubes:
                    ApplyFallingCubes();
                    break;

                case Bonus.RandomBonus:
                    Bonus random = _random.GetRandom();

                    if (random != Bonus.None)
                    {
                        Apply(random);
                    }

                    break;

                default:
                    return false;
            }

            Changed?.Invoke();

            return true;
        }

        private void ApplyStateful(Bonus bonus, BonusSettings settings)
        {
            BonusEffect effect = bonus switch
            {
                Bonus.Laser => new LaserEffect(bonus, settings, _context.Paddle.Weapon),
                Bonus.AutoPaddle => new AutoPaddleEffect(bonus, settings, _paddleState),
                Bonus.Shield => new ShieldEffect(bonus, settings, _context.Arena.Shield),
                Bonus.Portal => new PortalEffect(bonus, settings, _context.Arena.Portal),
                Bonus.PaddleBlock => new PaddleBlockEffect(bonus, settings, _paddleState),
                Bonus.Gravity => new GravityEffect(bonus, settings, _context.Paddle.Gravity),
                Bonus.InvertControl => new InvertControlEffect(bonus, settings, _paddleState),
                Bonus.Link => new LinkEffect(bonus, settings, _linkPrefab, _context.BallPool),
                Bonus.Unbreakable => new UnbreakableEffect(bonus, settings, _context.LevelCubes),
                Bonus.VisionFailure => new VisionFailureEffect(bonus, settings, _context.Camera),
                Bonus.Mirror => new MirrorPaddleEffect(bonus, settings, _paddleFactory, _paddleSettings, _context.Paddle),
                Bonus.SlowDown => new TimedStatEffect(
                    bonus,
                    settings,
                    _statsContainer,
                    Stat.BallSpeed,
                    settings.Value,
                    true),
                Bonus.PaddleLag => new TimedStatEffect(
                    bonus,
                    settings,
                    _statsContainer,
                    Stat.PaddleSpeed,
                    settings.Value,
                    false),
                Bonus.PowerPaddle => new TimedStatEffect(
                    bonus,
                    settings,
                    _statsContainer,
                    Stat.LaunchForce,
                    settings.Value,
                    false),
                _ => null,
            };

            if (effect == null)
            {
                Debug.LogWarning($"Effect for {bonus} not implemented yet (MVP-2)");

                return;
            }

            _active.Add(effect);
            effect.OnApply();
            Changed?.Invoke();

            if (effect.IsTimed)
            {
                _gameHUDPresenter.View(effect);
            }
        }

        private bool TryRemoveFinished(int index)
        {
            BonusEffect effect = _active[index];

            if (!effect.IsFinished)
            {
                return false;
            }

            effect.OnCancel();
            _active.RemoveAt(index);

            return true;
        }

        private void SpawnMultiple(int count)
        {
            Ball spawnBall = _context.BallPool.FirstActive;

            Vector3 origin = spawnBall != null
                ? spawnBall.transform.position
                : _context.Paddle.transform.position + Vector3.up * 0.5f;

            float force = _statsContainer.Stats[Stat.LaunchForce];
            float step = 360f / (count + 1);

            for (int i = 0; i < count; i++)
            {
                float angle = step * (i + 1);
                Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

                Ball ball = _context.BallPool.Get();
                ball.DisablePhysic();
                ball.transform.position = origin;
                ball.EnablePhysic();
                ball.Launch(direction * force);
            }
        }

        private void ApplyBonusTarget()
        {
            Cube target = _context.LevelCubes.MarkTarget();

            if (target == null)
            {
                return;
            }

            target.Destroyed += OnTargetDestroyed;

            void OnTargetDestroyed(Cube cube)
            {
                cube.Destroyed -= OnTargetDestroyed;

                Bonus random = _random.GetRandom();

                if (random != Bonus.None)
                {
                    _bonusDrop.SpawnAt(random, cube.transform.position);
                }
            }
        }

        private void ApplyFallingCubes()
        {
            int count = Mathf.Max(1, _context.LevelCubes.CubesCount / 2);
            Vector3 origin = _context.Arena.CubesPoint.position + (Vector3.up * 6f);

            _context.LevelCubes.SpawnFallingCubes(origin, count);
        }
    }
}
