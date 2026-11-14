using Assets.Game.Scripts.Settings;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [field: SerializeField]
        public SettingApplierSettings SettingApplierSettings { get; private set; }
    }
}
