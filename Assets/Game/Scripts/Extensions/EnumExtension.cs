using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Game.Scripts.Services
{
    public static class EnumExtension
    {
        public static IEnumerable<T> GetValues<T>()
            where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }
    }
}
