using UnityEngine;

namespace Assets.Game.Scripts.Extensions
{
    public static class ObjectExtension
    {
        public static void DontDestroyOnLoad(this Object @object)
        {
            Object.DontDestroyOnLoad(@object);
        }

        public static void Destroy(this Object @object)
        {
            Object.Destroy(@object);
        }
    }
}
