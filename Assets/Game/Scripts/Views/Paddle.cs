using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class Paddle : MonoBehaviour
    {
        [SerializeField] private Transform _ballPoint;
        [SerializeField] private MeshRenderer _meshRenderer;

        private Ball _ball;

        [field: SerializeField] public PassiveData PassiveData { get; private set; }
        [field: SerializeField] public Weapon Weapon { get; private set; }
        [field: SerializeField] public Gravity Gravity { get; private set; }
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }

        public float HalfSize => _meshRenderer.bounds.extents.x;

        public void AttachBall(Ball ball)
        {
            _ball = ball.ThrowIfNull();

            _ball.SetParent(this);
            _ball.SetPosition(_ballPoint);
            _ball.DisablePhysic();
        }

        public void LaunchBall(Vector3 force)
        {
            if (_ball == null)
            {
                return;
            }

            _ball.SetParent();
            _ball.EnablePhysic();
            _ball.Launch(force);
            _ball = null;
        }
    }
}
