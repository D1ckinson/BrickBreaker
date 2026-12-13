using System;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public class BonusTargetService : IDisposable
    {
        private readonly BonusRandomService _random;
        private readonly BonusDropService _bonusDrop;
        private readonly IReadOnlyEffectContext _context;

        private Cube _target;

        public BonusTargetService(
            BonusRandomService random,
            BonusDropService bonusDrop,
            IReadOnlyEffectContext context)
        {
            _random = random.ThrowIfNull();
            _bonusDrop = bonusDrop.ThrowIfNull();
            _context = context.ThrowIfNull();
        }

        public void Apply()
        {
            _target = _context.LevelCubes.MarkTarget();

            if (_target != null)
            {
                _target.Destroyed += OnTargetDestroyed;
            }
        }

        public void Dispose()
        {
            if (_target != null)
            {
                _target.Destroyed -= OnTargetDestroyed;
            }
        }

        private void OnTargetDestroyed(Cube cube)
        {
            cube.Destroyed -= OnTargetDestroyed;
            Bonus random = _random.GetRandom();

            if (random != Bonus.None)
            {
                _bonusDrop.SpawnAt(random, cube.transform.position);
            }
        }
    }
}
