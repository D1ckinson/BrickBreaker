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

        public static T Instantiate<T>(
            this T component, 
            Vector3 position, 
            Quaternion rotation, 
            Component parent)
            where T : Component
        {
            return Object.Instantiate(component, position, rotation, parent.transform);
        }

        public static void Enable(this Component component)
        {
            component.gameObject.SetActive(true);
        }

        public static void Disable(this Component component)
        {
            component.gameObject.SetActive(false);
        }

        public static void SetActive(this Component component, bool isActive)
        {
            component.gameObject.SetActive(isActive);
        }

        public static void SetPosition(this Component component, Component position)
        {
            component.transform.position = position.transform.position;
        }

        public static void SetPosition(this Component component, Vector3 position)
        {
            component.transform.position = position;
        }

        public static void SetParent(this Component component, Component parent = null)
        {
            component.transform.SetParent(parent == null ? null : parent.transform);
        }

        public static void DestroyGameObject(this Component component)
        {
            Object.Destroy(component.gameObject);
        }
    }
}
