using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.Bonuses
{
    public class BonusEffectFactory
    {
        private readonly LinkLine _linkPrefab;
        private readonly StatsContainer _stats;
        private readonly PaddleState _paddleState;
        private readonly BonusConfig _bonusConfig;
        private readonly PaddleFactory _paddleFactory;
        private readonly PaddleControllerSettings _paddleSettings;
        private readonly IReadOnlyEffectContext _context;

        public BonusEffectFactory(
            StatsContainer stats,
            GameConfig gameConfig,
            BonusConfig bonusConfig,
            PaddleState paddleState,
            PaddleFactory paddleFactory,
            IReadOnlyEffectContext context)
        {
            _stats = stats.ThrowIfNull();
            _bonusConfig = bonusConfig.ThrowIfNull();
            _paddleState = paddleState.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();

            _context = context.ThrowIfNull();

            gameConfig.ThrowIfNull();
            _linkPrefab = gameConfig.LinkPrefab;
            _paddleSettings = gameConfig.PaddleControllerSettings;
        }

        public BonusEffect Create(Bonus bonus)
        {
            bonus.ThrowIfDefault();

            BonusSettings settings = _bonusConfig.Settings[bonus];

            return bonus switch
            {
                Bonus.Laser => new LaserEffect(bonus, settings, _context.Paddle.Weapon),
                Bonus.AutoPaddle => new AutoPaddleEffect(bonus, settings, _paddleState),
                Bonus.Shield => new ShieldEffect(bonus, settings, _context.Arena.Shield),
                Bonus.Portal => new PortalEffect(bonus, settings, _context.Arena.Portal),
                Bonus.PaddleBlock => new PaddleBlockEffect(bonus, settings, _paddleState),
                Bonus.Gravity => new GravityEffect(bonus, settings, _context.Paddle.Gravity),
                Bonus.InvertControl => new InvertControlEffect(bonus, settings, _paddleState),
                Bonus.Link => new LinkEffect(bonus, settings, _linkPrefab, _context.BallPool),
                Bonus.Unbreakable => new UnbreakableEffect(bonus, settings, _context.LevelCubes),
                Bonus.VisionFailure => new VisionFailureEffect(bonus, settings, _context.Camera),
                Bonus.Mirror => new MirrorPaddleEffect(
                    bonus,
                    _context.Paddle,
                    settings,
                    _paddleFactory,
                    _paddleSettings),
                Bonus.SlowDown => new TimedStatEffect(
                    bonus,
                    settings,
                    _stats,
                    Stat.BallSpeed,
                    settings.Value,
                    true),
                Bonus.PaddleLag => new TimedStatEffect(
                    bonus,
                    settings,
                    _stats,
                    Stat.PaddleSpeed,
                    settings.Value,
                    false),
                Bonus.PowerPaddle => new TimedStatEffect(
                    bonus,
                    settings,
                    _stats,
                    Stat.LaunchForce,
                    settings.Value,
                    false),
                _ => null,
            };
        }
    }
}
