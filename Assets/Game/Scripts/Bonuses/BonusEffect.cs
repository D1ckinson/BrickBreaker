using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Bonuses
{
    public abstract class BonusEffect
    {
        public readonly EffectContext Context;

        protected BonusEffect(Bonus bonus, BonusSettings settings)
        {
            Bonus = bonus.ThrowIfDefault();
            settings.ThrowIfNull();

            Icon = settings.Icon;
            Duration = settings.Duration;

            TimeLeft = Duration;
            IsTimed = Duration > 0f;
        }

        public Bonus Bonus { get; }
        public Sprite Icon { get; }
        public bool IsTimed { get; }
        public float Duration { get; }

        public float TimeLeft { get; private set; }
        public bool IsFinished { get; private set; }

        public virtual void OnApply()
        {
        }

        public virtual void OnCancel()
        {
        }

        public virtual void OnBallLost()
        {
        }

        public void Tick(float deltaTime)
        {
            if (IsFinished || !IsTimed)
            {
                return;
            }

            TimeLeft -= deltaTime;

            if (TimeLeft <= 0f)
            {
                Finish();
            }
        }

        public void Finish()
        {
            IsFinished = true;
        }
    }
}
