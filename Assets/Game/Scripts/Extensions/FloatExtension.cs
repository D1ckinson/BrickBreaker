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

        public static float ClampMin(this float value, float min)
        {
            if (value < min)
            {
                return min;
            }

            return value;
        }

        public static float ClampMax(this float value, float max)
        {
            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
