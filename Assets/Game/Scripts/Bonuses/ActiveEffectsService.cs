using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Presenters;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public class ActiveEffectsService : ITickable, IDisposable
    {
        private readonly BonusConfig _config;
        private readonly BonusRandomService _random;
        private readonly BallSpawnService _ballSpawn;
        private readonly StatsContainer _statsContainer;
        private readonly BonusTargetService _bonusTarget;
        private readonly BonusEffectFactory _effectFactory;
        private readonly FallingCubesService _fallingCubes;
        private readonly GameHUDPresenter _gameHUDPresenter;
        private readonly IReadOnlyEffectContext _context;

        private readonly List<BonusEffect> _active = new();

        public ActiveEffectsService(
            BonusConfig config,
            BonusRandomService random,
            BallSpawnService ballSpawn,
            StatsContainer statsContainer,
            BonusTargetService bonusTarget,
            BonusEffectFactory effectFactory,
            FallingCubesService fallingCubes,
            GameHUDPresenter gameHUDPresenter,
            IReadOnlyEffectContext context)
        {
            _config = config.ThrowIfNull();
            _random = random.ThrowIfNull();
            _ballSpawn = ballSpawn.ThrowIfNull();
            _bonusTarget = bonusTarget.ThrowIfNull();
            _fallingCubes = fallingCubes.ThrowIfNull();
            _effectFactory = effectFactory.ThrowIfNull();
            _statsContainer = statsContainer.ThrowIfNull();
            _gameHUDPresenter = gameHUDPresenter.ThrowIfNull();

            _context = context.ThrowIfNull();
        }

        public event Action Changed;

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

            ApplyStateful(bonus);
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
                    _context.OnMoneyEarned?.Invoke((int)settings.Value);
                    break;

                case Bonus.Credits100:
                    _context.OnMoneyEarned?.Invoke((int)settings.Value);
                    break;

                case Bonus.OneUp:
                    _context.OnExtraLife?.Invoke();
                    break;

                case Bonus.Reset:
                    Reset();
                    break;

                case Bonus.ZapBricks:
                    _context.LevelCubes.ReplaceAllToCommon();
                    break;

                case Bonus.MultiBall:
                    _ballSpawn.SpawnMultiple((int)settings.Value);
                    break;

                case Bonus.EightBalls:
                    _ballSpawn.SpawnMultiple((int)settings.Value);
                    break;

                case Bonus.BonusTarget:
                    _bonusTarget.Apply();
                    break;

                case Bonus.FallingCubes:
                    _fallingCubes.Apply();
                    break;

                case Bonus.RandomBonus:
                    ApplyRandomBonus();
                    break;

                default:
                    return false;
            }

            Changed?.Invoke();

            return true;
        }

        private void Reset()
        {
            _statsContainer.Reset();
            CancelAll();
        }

        private void ApplyRandomBonus()
        {
            Bonus random = _random.GetRandom();

            if (random != Bonus.None)
            {
                Apply(random);
            }
        }

        private void ApplyStateful(Bonus bonus)
        {
            BonusEffect effect = _effectFactory.Create(bonus);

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

            if (effect.IsFinished == false)
            {
                return false;
            }

            effect.OnCancel();
            _active.RemoveAt(index);

            return true;
        }
    }
}
