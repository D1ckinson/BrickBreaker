using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class InfiniteRotator : MoveComponent
    {
        [SerializeField] private float _speed = 90f;

        private bool _isEnable;

        private void Update()
        {
            if (_isEnable == false)
            {
                return;
            }

            float angle = Time.deltaTime * _speed;
            transform.Rotate(Vector3.up, angle);
        }

        public override void EnableMove()
        {
            _isEnable = true;
        }
    }
}
