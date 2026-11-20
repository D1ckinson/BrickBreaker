using System;
using System.Collections.Generic;

namespace Assets.Game.Scripts.Extensions
{
    public static class IEnumerableExtension
    {
        public static int IndexOf<T>(this IEnumerable<T> items, Func<T, bool> predicate)
        {
            int counter = 0;

            foreach (T item in items)
            {
                if (predicate(item))
                {
                    return counter;
                }

                counter++;
            }

            return -1;
        }

        public static void ForEach<T>(this IEnumerable<T> items, Action<T> action)
        {
            foreach (T item in items)
            {
                action(item);
            }
        }
    }
}
