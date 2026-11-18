using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Paddle Config")]
    public class PaddleConfig : ScriptableObject
    {
        [field: SerializeField] public Paddle Prefab { get; private set; }
    }
}
