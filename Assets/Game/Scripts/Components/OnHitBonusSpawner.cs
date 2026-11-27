using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using VContainer;

namespace Assets.Game.Scripts.Components
{
    public class OnHitBonusSpawner : MonoBehaviour
    {
        [SerializeField] private Bonus _bonus = Bonus.Shield;

        private BonusDropService _bonusDropService;
        private IReadOnlyStatsContainer _statsContainer;

        [Inject]
        public void Construct(BonusDropService bonusDropService, IReadOnlyStatsContainer statsContainer)
        {
            _bonusDropService = bonusDropService.ThrowIfNull();
            _statsContainer = statsContainer.ThrowIfNull();
        }

        private void OnCollisionEnter(Collision collision)
        {
            collision.ThrowIfNull();

            if (collision.gameObject.TryGetComponent(out Cube _) == false ||
                Random.Range(0f, 1f) > _statsContainer.Stats[Stat.ShieldOnHitChance])
            {
                return;
            }

            _bonusDropService.SpawnAt(_bonus, transform.position);
        }
    }
}
