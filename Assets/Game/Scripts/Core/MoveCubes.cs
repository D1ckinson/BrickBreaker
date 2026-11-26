using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Core
{
    [RequireComponent(typeof(Button))]
    public class MoveCubes : MonoBehaviour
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
            MovePart deathWall = FindObjectOfType<MovePart>();

            if (deathWall != null)
            {
                deathWall.transform.position += new Vector3(-20, 0, 0);
            }
        }
    }
}
