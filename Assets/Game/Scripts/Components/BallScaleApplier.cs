using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Tools;
using UnityEngine;
using VContainer;

namespace Assets.Game.Scripts.Components
{
    public class BallScaleApplier : MonoBehaviour
    {
        private IReadOnlyStatsContainer _stats;

        [Inject]
        public void Construct(IReadOnlyStatsContainer stats)
        {
            _stats = stats.ThrowIfNull();
            _stats.StatChanged += OnStatChanged;
            Apply();
        }

        private void OnDestroy()
        {
            if (_stats != null)
            {
                _stats.StatChanged -= OnStatChanged;
            }
        }

        private void OnStatChanged(Stat stat, float value)
        {
            if (stat == Stat.BallScale)
            {
                Apply();
            }
        }

        private void Apply()
        {
            transform.localScale = Vector3.one * _stats.Stats[Stat.BallScale];
        }
    }
}
