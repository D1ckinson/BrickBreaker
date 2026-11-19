using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class Ball : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;

        public void DisablePhysic()
        {
            _rigidbody.isKinematic = true;
        }

        public void EnablePhysic()
        {
            _rigidbody.isKinematic = false;
        }

        public void Launch(Vector3 force)
        {
            _rigidbody.velocity = force;
        }
    }
}
