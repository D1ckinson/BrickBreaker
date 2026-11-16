using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Settings;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [field: SerializeField]
        public LevelsGraph LevelsGraph { get; private set; }

        [field: SerializeField]
        public NodePainterSettings NodePainterSettings { get; private set; }

        [field: SerializeField]
        public SettingApplierSettings SettingApplierSettings { get; private set; }

        [field: SerializeField]
        public CameraAnimatorSettings CameraAnimatorSettings { get; private set; }

        [field: SerializeField]
        public CameraControllerSettings CameraControllerSettings { get; private set; }

        [field: SerializeField]
        public LevelsGraphViewBuilderSettings LevelsGraphViewBuilderSettings { get; private set; }
    }
}
