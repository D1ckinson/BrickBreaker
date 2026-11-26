using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Core
{
    [RequireComponent(typeof(Button))]
    public class MoveDeathWallButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void Start()
        {
            _button.Subscribe(Move);
        }

        private void Move()
        {
            DeathWall deathWall = FindObjectOfType<DeathWall>();

            if (deathWall != null)
            {
                deathWall.transform.position = new(0, 0, -20);
            }
        }
    }
}
