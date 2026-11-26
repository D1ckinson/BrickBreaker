using System.Collections.Generic;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Views;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [field: SerializeField]
        private Ball[] _ballPrefabs;

        [field: SerializeField]
        private LevelCubes[] _levelCubes;

        [field: SerializeField]
        private PaddleConfig[] _paddleConfigs;

        [field: SerializeField]
        private SerializedDictionary<Stat, StatValue> _stats;

        [field: Space]
        [field: SerializeField]
        public Arena Arena { get; private set; }

        [field: Space]
        [field: SerializeField]
        public LinkLine LinkPrefab { get; private set; }

        [field: Space]
        [field: SerializeField]
        public LevelsGraph LevelsGraph { get; private set; }

        [field: Space]
        [field: SerializeField]
        public NodePainterSettings NodePainterSettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public CameraFactorySettings CameraFactorySettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public SettingApplierSettings SettingApplierSettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public CameraAnimatorSettings CameraAnimatorSettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public CameraControllerSettings CameraControllerSettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public PaddleControllerSettings PaddleControllerSettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public BallSpeedNormalizerSettings BallSpeedNormalizerSettings { get; private set; }

        [field: Space]
        [field: SerializeField]
        public LevelsGraphViewBuilderSettings LevelsGraphViewBuilderSettings { get; private set; }

        public IReadOnlyList<Ball> BallPrefabs => _ballPrefabs;
        public IReadOnlyList<LevelCubes> LevelCubes => _levelCubes;
        public IReadOnlyList<PaddleConfig> PaddleConfigs => _paddleConfigs;
        public IReadOnlyDictionary<Stat, StatValue> Stats => _stats;
    }
}
