using UnityEngine;

namespace Assets.Game.Scripts.Extensions
{
    public static class FloatExtension
    {
        public static float Clamp(this float value, Vector2 clamp)
        {
            if (value < clamp.x)
            {
                return clamp.x;
            }

            if (value > clamp.y)
            {
                return clamp.y;
            }

            return value;
        }
    }
}
