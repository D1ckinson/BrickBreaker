using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Controllers;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.StateMachineLogic.Base;
using Assets.Game.Scripts.StateMachineLogic.GameStates;
using Assets.Game.Scripts.UI.Presenters;
using Assets.Game.Scripts.Views;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Assets.Game.Scripts.Core
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private UIConfig _uiConfig;
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private AudioConfig _audioConfig;
        [SerializeField] private BonusConfig _bonusConfig;

        protected override void Awake()
        {
            this.DontDestroyOnLoad();
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_uiConfig);
            builder.RegisterInstance(_gameConfig);
            builder.RegisterInstance(_audioConfig);
            builder.RegisterInstance(_bonusConfig);

            builder.Register<EffectContext>(Lifetime.Singleton)
                .As<IReadOnlyEffectContext>()
                .AsSelf();

            builder.Register<BallSpawnService>(Lifetime.Singleton);
            builder.Register<BonusPickupFactory>(Lifetime.Singleton);
            builder.Register<BonusRandomService>(Lifetime.Singleton);
            builder.Register<BonusTargetService>(Lifetime.Singleton);
            builder.Register<BonusEffectFactory>(Lifetime.Singleton);
            builder.Register<FallingCubesService>(Lifetime.Singleton);
            builder.RegisterEntryPoint<BonusDropService>().AsSelf();
            builder.RegisterEntryPoint<ActiveEffectsService>().AsSelf();

            builder.Register<GameSession>(Lifetime.Singleton);

            builder.Register<SceneLoader>(Lifetime.Singleton);
            builder.Register<AudioPlayer>(Lifetime.Singleton);
            builder.Register<NodePainter>(Lifetime.Singleton);
            builder.Register<NodeClicker>(Lifetime.Singleton);
            builder.Register<PaddleState>(Lifetime.Singleton);
            builder.Register<EconomySaver>(Lifetime.Singleton);
            builder.Register<ProgressSaver>(Lifetime.Singleton);
            builder.Register<SettingsSaver>(Lifetime.Singleton);
            builder.Register<SettingApplier>(Lifetime.Singleton);
            builder.Register<CameraAnimator>(Lifetime.Singleton);
            builder.Register<WindowProvider>(Lifetime.Singleton);
            builder.Register<BallPoolService>(Lifetime.Singleton);
            builder.Register<SaveInitializer>(Lifetime.Singleton);
            builder.Register<TransitionRequest>(Lifetime.Singleton);
            builder.Register<LevelsGraphViewBuilder>(Lifetime.Singleton);

            builder.Register<CameraFactory>(Lifetime.Singleton);
            builder.Register<WindowFactory>(Lifetime.Singleton);
            builder.Register<PaddleFactory>(Lifetime.Singleton);
            builder.Register<ShopItemFactory>(Lifetime.Singleton);
            builder.Register<IFactory<Ball>, BallFactory>(Lifetime.Singleton);

            builder.Register<StatsContainer>(Lifetime.Singleton)
                .As<IReadOnlyStatsContainer>()
                .AsSelf();

            builder.Register<InputReader>(Lifetime.Singleton)
                .As<IReadOnlyInputReader>()
                .AsSelf();

            builder.RegisterEntryPoint<SaveData>().AsSelf();
            builder.RegisterEntryPoint<CameraController>().AsSelf();
            builder.RegisterEntryPoint<PaddleController>().AsSelf();
            builder.RegisterEntryPoint<CameraTiltTracker>().AsSelf();

            builder.Register<MenuHUDPresenter>(Lifetime.Singleton);
            builder.Register<GameHUDPresenter>(Lifetime.Singleton);
            builder.Register<MenuWindowPresenter>(Lifetime.Singleton);
            builder.Register<PaddleShopPresenter>(Lifetime.Singleton);
            builder.Register<GamePauseWindowPresenter>(Lifetime.Singleton);
            builder.Register<LevelPreviewWindowPresenter>(Lifetime.Singleton);

            builder.Register<MenuState>(Lifetime.Singleton);
            builder.Register<GameState>(Lifetime.Singleton);
            builder.Register<LevelSelectionState>(Lifetime.Singleton);

            builder.Register<StateMachine>(Lifetime.Singleton);

            builder.RegisterEntryPoint<Bootstrap>();
        }
    }
}
