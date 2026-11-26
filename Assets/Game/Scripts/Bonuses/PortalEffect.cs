using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class PortalEffect : BonusEffect
    {
        private readonly Transform _portal;

        public PortalEffect(Bonus bonus, BonusSettings settings, Transform portal)
            : base(bonus, settings)
        {
            _portal = portal.ThrowIfNull();
        }

        public override void OnApply()
        {
            _portal.Enable();
        }

        public override void OnCancel()
        {
            _portal.Disable();
        }
    }
}
