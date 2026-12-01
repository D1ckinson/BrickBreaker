using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Ball Config")]
    public class BallConfig : ScriptableObject
    {
        [field: Min(0)]
        [field: SerializeField]
        public int UnlockPrice { get; private set; }

        [field: SerializeField] public Ball Prefab { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}
