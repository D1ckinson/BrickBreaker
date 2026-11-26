using System;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class BonusDropService : ITickable, IDisposable
    {
        private const int LaserThreshold = 3;
        private const float LaserCooldown = 15f;
        private const float SpawnPositionY = 0.6f;

        private readonly BonusPickupFactory _factory;
        private readonly BonusRandomService _random;
        private readonly IReadOnlyStatsContainer _stats;

        private Pool<BonusPickup> _pool;
        private Arena _arena;
        private LevelCubes _levelCubes;
        private int _totalCubes;
        private int _destroyedCubes;

        private bool _laserActive;
        private float _laserTimer;

        public BonusDropService(
            BonusPickupFactory factory,
            BonusRandomService random,
            IReadOnlyStatsContainer stats)
        {
            _factory = factory.ThrowIfNull();
            _random = random.ThrowIfNull();
            _stats = stats.ThrowIfNull();
        }

        public void Start(Arena arena, LevelCubes levelCubes)
        {
            _arena = arena.ThrowIfNull();
            _levelCubes = levelCubes.ThrowIfNull();
            _totalCubes = _levelCubes.CubesCount;
            _destroyedCubes = 0;
            _laserActive = false;
            _laserTimer = 0f;

            _pool?.Dispose();
            _pool = new Pool<BonusPickup>(_factory);
        }

        public void Stop()
        {
            _totalCubes = 0;
            _destroyedCubes = 0;

            _laserTimer = 0f;
            _laserActive = false;

            _pool?.Dispose();

            _pool = null;
            _arena = null;
            _levelCubes = null;
        }

        public void OnCubeDestroyed(Vector3 position)
        {
            _destroyedCubes++;

            RollRegularDrop(position);

            int remaining = _totalCubes - _destroyedCubes;

            if (remaining <= LaserThreshold && !_laserActive)
            {
                _laserActive = true;
                _laserTimer = 0f;
            }
        }

        public void Tick()
        {
            if (!_laserActive || _arena == null)
            {
                return;
            }

            _laserTimer -= Time.deltaTime;

            if (_laserTimer > 0f)
            {
                return;
            }

            _laserTimer = LaserCooldown;
            Spawn(Bonus.Laser, GetLaserSpawnPosition());
        }

        public void Dispose()
        {
            Stop();
        }

        private void RollRegularDrop(Vector3 position)
        {
            float chance = _stats.Stats[Stat.BonusDropChance];

            if (Random.value > chance)
            {
                return;
            }

            Bonus bonus = _random.GetRandom();

            if (bonus == Bonus.None)
            {
                return;
            }

            Spawn(bonus, position);
        }

        private void Spawn(Bonus bonus, Vector3 position)
        {
            if (_pool == null)
            {
                return;
            }

            BonusPickup pickup = _pool.Get();
            position.y = SpawnPositionY;
            pickup.SetPosition(position);
            pickup.Initialize(bonus);
        }

        private Vector3 GetLaserSpawnPosition()
        {
            Vector3 pos = _arena.LaserPoint.position;
            pos.x += Random.Range(-1f, 1f);

            return pos;
        }

        //
        public void SpawnDebug(Bonus bonus)
        {
            if (_arena == null)
            {
                Debug.LogWarning("BonusDropService.SpawnDebug: no arena (game not in progress)");

                return;
            }

            Spawn(bonus, GetLaserSpawnPosition());
        }
    }
}
