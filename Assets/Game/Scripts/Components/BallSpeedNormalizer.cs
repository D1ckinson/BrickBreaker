using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using UnityEngine;
using VContainer;

namespace Assets.Game.Scripts.Components
{
    public class BallSpeedNormalizer : MonoBehaviour
    {
        private const float SpeedEpsilon = 0.001f;

        [SerializeField] private Rigidbody _rigidbody;

        private BallSpeedNormalizerSettings _settings;
        private IReadOnlyStatsContainer _statsContainer;

        private void FixedUpdate()
        {
            if (_settings == null ||
                _rigidbody == null ||
                _statsContainer == null)
            {
                return;
            }

            StabilizeSpeed();
        }

        [Inject]
        public void Construct(GameConfig gameConfig, IReadOnlyStatsContainer statsContainer)
        {
            gameConfig.ThrowIfNull();
            _statsContainer = statsContainer.ThrowIfNull();

            _settings = gameConfig.BallSpeedNormalizerSettings;
        }

        private void StabilizeSpeed()
        {
            Vector3 velocity = _rigidbody.velocity;
            float currentSpeed = velocity.magnitude;
            float targetSpeed = _statsContainer.Stats[Stat.BallSpeed];

            if (currentSpeed <= SpeedEpsilon ||
                Mathf.Abs(currentSpeed - targetSpeed) <= _settings.SpeedTolerance)
            {
                return;
            }

            Vector3 direction = velocity / currentSpeed;

            float smoothing = 1f - Mathf.Exp(-_settings.SmoothingRate * Time.fixedDeltaTime);
            float newSpeed = Mathf.Lerp(currentSpeed, targetSpeed, smoothing);

            _rigidbody.velocity = direction * newSpeed;
        }
    }
}
