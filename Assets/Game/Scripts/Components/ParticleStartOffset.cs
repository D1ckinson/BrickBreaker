using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class ParticleStartOffset : MonoBehaviour
    {
        private const float OffsetMultiplier = 2f;

        [SerializeField] private ParticleSystem _system;

        private void Start()
        {
            float duration = _system.main.duration;

            _system.Simulate(duration * OffsetMultiplier, true, true);
            _system.Play();
        }
    }
}
