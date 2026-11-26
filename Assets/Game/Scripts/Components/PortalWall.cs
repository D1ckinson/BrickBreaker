using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class PortalWall : MonoBehaviour
    {
        [SerializeField] private Collider _linkPortal;
        [SerializeField] private Vector2 _exitDirection = Vector2.right;
        [SerializeField][Min(0f)] private float _safetyMargin = 0.05f;

        private void OnValidate()
        {
            if (_exitDirection != Vector2.zero)
            {
                _exitDirection.Normalize();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            other.ThrowIfNull();

            if (other.TryGetComponent(out Ball ball))
            {
                TeleportBall(other, ball);
            }
        }

        private void TeleportBall(Collider ballCollider, Ball ball)
        {
            Vector3 direction = new Vector3(_exitDirection.x, 0f, _exitDirection.y).normalized;
            Vector3 absDirection = new(Mathf.Abs(direction.x), 0f, Mathf.Abs(direction.z));

            float ballRadius = Vector3.Dot(ballCollider.bounds.extents, absDirection);
            float portalHalf = Vector3.Dot(_linkPortal.bounds.extents, absDirection);
            float offset = portalHalf + ballRadius + _safetyMargin;

            Vector3 portalExit = _linkPortal.bounds.center + direction * offset;
            Vector3 currentPosition = ballCollider.transform.position;

            float positionX = Mathf.Lerp(currentPosition.x, portalExit.x, absDirection.x);
            float positionZ = Mathf.Lerp(currentPosition.z, portalExit.z, absDirection.z);

            ball.Teleport(new Vector3(positionX, currentPosition.y, positionZ));
        }
    }
}
