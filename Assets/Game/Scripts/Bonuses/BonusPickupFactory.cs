using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Tools;
using VContainer;
using VContainer.Unity;

namespace Assets.Game.Scripts.Bonuses
{
    [UnityEngine.Scripting.Preserve]
    public class BonusPickupFactory : IFactory<BonusPickup>
    {
        private readonly IObjectResolver _resolver;
        private readonly BonusConfig _config;

        public BonusPickupFactory(IObjectResolver resolver, BonusConfig config)
        {
            _resolver = resolver.ThrowIfNull();
            _config = config.ThrowIfNull();
        }

        public BonusPickup Create()
        {
            return _resolver.Instantiate(_config.PickupPrefab);
        }
    }
}
