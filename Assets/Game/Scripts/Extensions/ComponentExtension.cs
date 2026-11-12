using UnityEngine;

namespace Assets.Game.Scripts.Extensions
{
    public static class ComponentExtension
    {
        public static T Instantiate<T>(this T component)
            where T : Component
        {
            return Object.Instantiate(component);
        }

        public static T Instantiate<T>(this T component, Component parent)
            where T : Component
        {
            return Object.Instantiate(component, parent.transform);
        }
    }
}
