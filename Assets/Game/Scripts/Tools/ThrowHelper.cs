using System;

namespace Assets.Game.Scripts.Tools
{
    public static class ThrowHelper
    {
        public static T ThrowIfNull<T>(this T argument)
            where T : class
        {
            if (argument == null)
            {
                throw new ArgumentNullException();
            }

            return argument;
        }

        public static T ThrowIfDefault<T>(this T argument)
            where T : struct
        {
            if (argument.Equals(default))
            {
                throw new ArgumentException();
            }

            return argument;
        }

        public static void ThrowIfTrue(this bool isTrue)
        {
            if (isTrue)
            {
                throw new ArgumentException();
            }
        }

        public static int ThrowIfNegative(this int value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            return value;
        }
    }
}
