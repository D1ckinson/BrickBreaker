using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [field: SerializeField] 
        public string Prefix { get; private set; } = "level: ";
    }
}
