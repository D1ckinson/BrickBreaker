using Assets.Game.Scripts.Tools;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public class FallingCubesService
    {
        private const float OffsetY = 6f;

        private readonly IReadOnlyEffectContext _context;

        public FallingCubesService(IReadOnlyEffectContext context)
        {
            _context = context.ThrowIfNull();
        }

        public void Apply()
        {
            int count = Mathf.Max(1, _context.LevelCubes.CubesCount / 2);
            Vector3 origin = _context.Arena.CubesPoint.position + (Vector3.up * OffsetY);

            _context.LevelCubes.SpawnFallingCubes(origin, count);
        }
    }
}
