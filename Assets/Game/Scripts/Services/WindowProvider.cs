using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;

namespace Assets.Game.Scripts.Services
{
    public class WindowProvider
    {
        private readonly UIConfig _uiConfig;
        private readonly Dictionary<Type, WindowData> _windows = new();

        private GameCanvas _canvas;

        public WindowProvider(UIConfig uiConfig)
        {
            _uiConfig = uiConfig.ThrowIfNull();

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
                data.Instance = Create(data.Prefab);
            }

            return (T)data.Instance;
        }

        private Window Create(Window prefab)
        {
            if (_canvas == null)
            {
                _canvas = _uiConfig.Canvas.Instantiate();
            }

            return prefab.Instantiate(_canvas.GetParent(prefab.WindowLayer));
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
