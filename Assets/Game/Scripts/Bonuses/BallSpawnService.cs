using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public class BallSpawnService
    {
        private readonly StatsContainer _stats;
        private readonly BallPoolService _ballPool;

        public BallSpawnService(StatsContainer stats, BallPoolService ballPool)
        {
            _stats = stats.ThrowIfNull();
            _ballPool = ballPool.ThrowIfNull();
        }

        public void SpawnMultiple(int count)
        {
            Ball originBall = _ballPool.FirstActive;

            if (originBall == null)
            {
                return;
            }

            Vector3 position = originBall.transform.position;
            float force = _stats.Stats[Stat.LaunchForce];
            float step = 360f / (count + 1);

            for (int i = 0; i < count; i++)
            {
                float angle = step * (i + 1);
                Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

                Ball ball = _ballPool.Get();
                ball.DisablePhysic();
                ball.transform.position = position;
                ball.EnablePhysic();
                ball.Launch(direction * force);
            }
        }
    }
}
