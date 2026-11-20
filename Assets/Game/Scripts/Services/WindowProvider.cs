using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class WindowProvider
    {
        private readonly UIConfig _uiConfig;
        private readonly WindowFactory _windowFactory;
        private readonly Dictionary<Type, WindowData> _windows = new();

        public WindowProvider(UIConfig uiConfig, WindowFactory windowFactory)
        {
            _uiConfig = uiConfig.ThrowIfNull();
            _windowFactory = windowFactory.ThrowIfNull();

            foreach (Window window in _uiConfig.Windows)
            {
                _windows[window.GetType()] = new(window);
            }
        }

        public T Get<T>()
            where T : Window
        {
            WindowData data = _windows[typeof(T)];

            if (data.Instance == null)
            {
                data.Instance = _windowFactory.Create(data.Prefab);
            }

            return (T)data.Instance;
        }

        public bool TryGet<T>(out T window)
            where T : Window
        {
            WindowData data = _windows[typeof(T)];
            window = (T)data.Instance;

            return window != null;
        }

        private class WindowData
        {
            public readonly Window Prefab;

            public Window Instance;

            public WindowData(Window prefab)
            {
                Prefab = prefab;
            }
        }
    }
}
