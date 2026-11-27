using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using UnityEngine;

namespace Assets.Game.Scripts.Tools
{
    public class Pool<T> : IDisposable
        where T : Component, IPoolable<T>
    {
        private readonly Func<T> _factoryMethod;
        private readonly List<T> _all = new();
        private readonly Stack<T> _stack = new();
        private readonly HashSet<T> _active = new();

        public Pool(IFactory<T> factory)
        {
            factory.ThrowIfNull();

            _factoryMethod = factory.Create;
        }

        public Pool(Func<T> factoryMethod)
        {
            _factoryMethod = factoryMethod.ThrowIfNull();
        }

        public int ActiveCount => _active.Count;
        public IReadOnlyCollection<T> Active => _active;

        public T Get()
        {
            T item = _stack.Count > 0 ? _stack.Pop() : Create();

            _active.Add(item);
            item.Enable();

            return item;
        }

        public void ForEach(Action<T> action)
        {
            action.ThrowIfNull();

            foreach (T item in _all)
            {
                if (item != null)
                {
                    action.Invoke(item);
                }
            }
        }

        public void Dispose()
        {
            _stack.ForEach(Destroy);
            _active.ForEach(Destroy);

            _stack.Clear();
            _active.Clear();
        }

        private T Create()
        {
            T item = _factoryMethod.Invoke();
            item.Deactivated += OnDeactivated;

            _all.Add(item);

            return item;
        }

        private void OnDeactivated(T poolable)
        {
            poolable.ThrowIfNull();

            if (_active.Remove(poolable) == false)
            {
                return;
            }

            _stack.Push(poolable);
        }

        private void Destroy(T item)
        {
            if (item != null)
            {
                item.Deactivated -= OnDeactivated;
                item.DestroyGameObject();
            }
        }
    }
}
