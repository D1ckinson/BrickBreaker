using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public abstract class PaddleMimic : MonoBehaviour
    {
        public Paddle Paddle { get; private set; }

        public void Mimic(Paddle paddle)
        {
            Paddle = paddle.ThrowIfNull();
        }
    }
}
