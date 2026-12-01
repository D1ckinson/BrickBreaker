using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Assets.Game.Scripts.UI.Presenters
{
    [UnityEngine.Scripting.Preserve]
    public class ShopItemFactory
    {
        private readonly BallShopItem _shopItemPrefab;
        private readonly IObjectResolver _objectResolver;

        public ShopItemFactory(UIConfig uIConfig, IObjectResolver objectResolver)
        {
            uIConfig.ThrowIfNull();
            _objectResolver = objectResolver.ThrowIfNull();

            _shopItemPrefab = uIConfig.BallShopItem;
        }

        public BallShopItem Create(Transform parent)
        {
            parent.ThrowIfNull();

            return _objectResolver.Instantiate(_shopItemPrefab, parent);
        }
    }
}
