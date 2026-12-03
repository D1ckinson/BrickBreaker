using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    [RequireComponent(typeof(Rigidbody))]
    public class MirrorPaddleSync : MonoBehaviour
    {
        private Vector2 _pivot;
        private Rigidbody _rigidbody;
        private Transform _mainPaddle;

        public void Initialize(Transform mainPaddle, Vector2 lockX, Vector2 lockZ)
        {
            _mainPaddle = mainPaddle.ThrowIfNull();

            _rigidbody = GetComponent<Rigidbody>();
            _pivot = new Vector2((lockX.x + lockX.y) * 0.5f, (lockZ.x + lockZ.y) * 0.5f);
        }

        private void Update()
        {
            if (_mainPaddle != null)
            {
                transform.localScale = _mainPaddle.localScale;
            }
        }

        private void FixedUpdate()
        {
            if (_mainPaddle == null)
            {
                return;
            }

            Vector3 mainPosition = _mainPaddle.position;

            float mirrorX = (2f * _pivot.x) - mainPosition.x;
            float mirrorZ = (2f * _pivot.y) - mainPosition.z;

            Vector3 targetPosition = new(mirrorX, mainPosition.y, mirrorZ);
            _rigidbody.MovePosition(targetPosition);
        }
    }
}
