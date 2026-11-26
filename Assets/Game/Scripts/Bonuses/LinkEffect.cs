using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class LinkEffect : BonusEffect
    {
        private readonly LinkLine _linkPrefab;
        private readonly BallPoolService _ballPool;

        private LinkLine _activeLink;

        public LinkEffect(Bonus bonus, BonusSettings settings, LinkLine linkPrefab, BallPoolService ballPool)
            : base(bonus, settings)
        {
            _ballPool = ballPool.ThrowIfNull();
            _linkPrefab = linkPrefab.ThrowIfNull();
        }

        public override void OnApply()
        {
            List<Ball> activeBalls = _ballPool.Active.ToList();

            if (activeBalls.Count < 2)
            {
                return;
            }

            int index1 = Random.Range(0, activeBalls.Count);
            int index2 = Random.Range(0, activeBalls.Count);

            while (index1 == index2)
            {
                index2 = Random.Range(0, activeBalls.Count);
            }

            _activeLink = _linkPrefab.Instantiate();
            _activeLink.Initialize(activeBalls[index1].transform, activeBalls[index2].transform);
        }

        public override void OnCancel()
        {
            if (_activeLink == null)
            {
                return;
            }

            _activeLink.DestroyGameObject();
            _activeLink = null;
        }
    }
}
