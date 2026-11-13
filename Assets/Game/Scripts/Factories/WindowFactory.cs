using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Assets.Game.Scripts.Factories
{
    [UnityEngine.Scripting.Preserve]
    public class WindowFactory
    {
        private readonly UIConfig _uiConfig;
        private readonly IObjectResolver _resolver;

        private GameCanvas _canvas;

        public WindowFactory(IObjectResolver resolver, UIConfig uiConfig)
        {
            _resolver = resolver.ThrowIfNull();
            _uiConfig = uiConfig.ThrowIfNull();
        }

        public Window Create(Window prefab)
        {
            prefab.ThrowIfNull();

            if (_canvas == null)
            {
                _canvas = _uiConfig.Canvas.Instantiate();
            }

            Transform parent = _canvas.GetParent(prefab.WindowLayer);

            return _resolver.Instantiate(prefab, parent);
        }
    }
}
