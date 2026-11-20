using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class DeathWall : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            other.ThrowIfNull();

            if (other.TryGetComponent(out Ball ball))
            {
                ball.Disable();
            }
        }
    }
}
