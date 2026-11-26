using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.Bonuses
{
    public class MirrorPaddleEffect : BonusEffect
    {
        private readonly Paddle _mainPaddle;
        private readonly PaddleFactory _paddleFactory;
        private readonly PaddleControllerSettings _controllerSettings;

        private Paddle _mirrorPaddle;

        public MirrorPaddleEffect(
            Bonus bonus,
            Paddle mainPaddle,
            BonusSettings settings,
            PaddleFactory paddleFactory,
            PaddleControllerSettings controllerSettings)
            : base(bonus, settings)
        {
            _mainPaddle = mainPaddle.ThrowIfNull();
            _paddleFactory = paddleFactory.ThrowIfNull();
            _controllerSettings = controllerSettings.ThrowIfNull();
        }

        public override void OnApply()
        {
            _mirrorPaddle = _paddleFactory.Create(0);

            MirrorPaddleSync MirrorPaddle = _mirrorPaddle.gameObject.AddComponent<MirrorPaddleSync>();
            MirrorPaddle.Initialize(
                _mainPaddle.transform,
                _controllerSettings.LockX,
                _controllerSettings.LockZ);
        }

        public override void OnCancel()
        {
            if (_mirrorPaddle != null)
            {
                _mirrorPaddle.DestroyGameObject();
                _mirrorPaddle = null;
            }
        }
    }
}
