using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class Arena : MonoBehaviour
    {
        [field: SerializeField] public Transform Shield { get; private set; }
        [field: SerializeField] public Transform Portal { get; private set; }
        [field: SerializeField] public Transform CubesPoint { get; private set; }
        [field: SerializeField] public Transform LaserPoint { get; private set; }
        [field: SerializeField] public Transform CameraPoint { get; private set; }
        [field: SerializeField] public Transform PaddlePoint { get; private set; }
    }
}
