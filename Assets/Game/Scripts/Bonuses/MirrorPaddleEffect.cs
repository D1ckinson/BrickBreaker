using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class MirrorPaddleEffect : BonusEffect
    {
        private readonly PaddleFactory _paddleFactory;
        private readonly PaddleControllerSettings _controllerSettings;
        private readonly Paddle _mainPaddle;

        private Paddle _mirrorPaddle;

        public MirrorPaddleEffect(
            Bonus bonus,
            BonusSettings settings,
            PaddleFactory paddleFactory,
            PaddleControllerSettings controllerSettings,
            Paddle mainPaddle)
            : base(bonus, settings)
        {
            _paddleFactory = paddleFactory.ThrowIfNull();
            _controllerSettings = controllerSettings.ThrowIfNull();
            _mainPaddle = mainPaddle.ThrowIfNull();
        }

        public override void OnApply()
        {
            // Создаем платформу (используем индекс 0 как дефолтный, или можно передавать текущий индекс игрока)
            _mirrorPaddle = _paddleFactory.Create(0);

            // Добавляем компонент синхронизации
            var sync = _mirrorPaddle.gameObject.AddComponent<MirrorPaddleSync>();
            sync.Initialize(
                _mainPaddle,
                _controllerSettings.LockX,
                _controllerSettings.LockZ);
        }

        public override void OnCancel()
        {
            if (_mirrorPaddle != null)
            {
                Object.Destroy(_mirrorPaddle.gameObject);
                _mirrorPaddle = null;
            }
        }
    }
}
