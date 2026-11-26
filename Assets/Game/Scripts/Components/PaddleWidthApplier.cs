using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Tools;
using UnityEngine;
using VContainer;

namespace Assets.Game.Scripts.Components
{
    public class PaddleWidthApplier : MonoBehaviour
    {
        private IReadOnlyStatsContainer _stats;
        private float _defaultWidth;

        private void Awake()
        {
            _defaultWidth = transform.localScale.x;
        }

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
            if (stat == Stat.PaddleWidth)
            {
                Apply();
            }
        }

        private void Apply()
        {
            float multiplier = _stats.Stats[Stat.PaddleWidth];
            Vector3 scale = transform.localScale;
            scale.x = _defaultWidth * multiplier;
            transform.localScale = scale;
        }
    }
}
