using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Paddle Config")]
    public class PaddleConfig : ScriptableObject
    {
        [field: Min(0)]
        [field: SerializeField]
        public int UnlockPrice { get; private set; } = 10;

        [field: TextArea]
        [field: SerializeField]
        public string PassiveDescription { get; private set; } = "";

        [field: SerializeField] public Paddle Prefab { get; private set; }
    }
}
