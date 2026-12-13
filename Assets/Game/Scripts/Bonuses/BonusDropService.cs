using System;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public class BonusDropService : ITickable, IDisposable
    {
        private const int LaserThreshold = 3;
        private const float LaserCooldown = 15f;
        private const float SpawnPositionY = 0.6f;

        private readonly BonusRandomService _random;
        private readonly BonusPickupFactory _factory;
        private readonly IReadOnlyStatsContainer _stats;

        private Arena _arena;
        private LevelCubes _levelCubes;
        private Pool<BonusPickup> _pool;

        private bool _laserActive;
        private float _laserTimer;

        public BonusDropService(
            BonusRandomService random,
            BonusPickupFactory factory,
            IReadOnlyStatsContainer stats)
        {
            _stats = stats.ThrowIfNull();
            _random = random.ThrowIfNull();
            _factory = factory.ThrowIfNull();
        }

        public void Start(Arena arena, LevelCubes levelCubes)
        {
            _arena = arena.ThrowIfNull();
            _levelCubes = levelCubes.ThrowIfNull();

            _laserTimer = 0f;
            _laserActive = false;

            _pool?.Dispose();
            _pool = new Pool<BonusPickup>(_factory);
        }

        public void Stop()
        {
            _laserTimer = 0f;
            _laserActive = false;

            _pool?.Dispose();

            _pool = null;
            _arena = null;
            _levelCubes = null;
        }

        public void OnCubeDestroyed(Vector3 position)
        {
            RollRegularDrop(position);

            if (_levelCubes.CubesCount > LaserThreshold ||
                _laserActive)
            {
                return;
            }

            _laserTimer = 0f;
            _laserActive = true;
        }

        public void SpawnAt(Bonus bonus, Vector3 position)
        {
            if (_arena == null)
            {
                return;
            }

            Spawn(bonus, position);
        }

        public void Tick()
        {
            if (_laserActive == false || _arena == null)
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
            Vector3 position = _arena.LaserPoint.position;
            position.x += Random.Range(-1f, 1f);

            return position;
        }

        //
        public void SpawnDebug(Bonus bonus)
        {
            if (_arena == null)
            {
                Debug.LogWarning("No arena (game not in progress)");

                return;
            }

            Spawn(bonus, GetLaserSpawnPosition());
        }
    }
}
