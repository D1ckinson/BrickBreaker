using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class Paddle : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;

        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }

        public float HalfSize => _meshRenderer.bounds.extents.x;
    }
}
