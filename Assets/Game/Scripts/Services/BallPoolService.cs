using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.Services
{
    public sealed class BallPoolService : IDisposable
    {
        private readonly IFactory<Ball> _factory;

        private Pool<Ball> _pool;

        public BallPoolService(IFactory<Ball> factory)
        {
            _factory = factory.ThrowIfNull();
        }

        public event Action<Ball> BallSpawned;

        public int ActiveCount => _pool?.ActiveCount ?? 0;
        public Ball FirstActive => _pool?.Active.FirstOrDefault();

        public IReadOnlyCollection<Ball> Active => _pool?.Active;

        public void Reset()
        {
            _pool?.Dispose();
            _pool = new Pool<Ball>(_factory);
        }

        public Ball Get()
        {
            Ball ball = _pool.Get();
            BallSpawned?.Invoke(ball);

            return ball;
        }

        public void Dispose()
        {
            _pool?.Dispose();
            _pool = null;
        }
    }
}
