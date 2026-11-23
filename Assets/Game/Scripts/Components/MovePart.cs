using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class MovePart : MonoBehaviour
    {
        [SerializeField] private Cube[] _cubes;

        private void Awake()
        {
            _cubes.ForEach(cube => cube.Hited += OnHited);
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void OnHited()
        {
            foreach (Cube cube in _cubes)
            {
                cube.SetParent();
                cube.EnablePhysic();
            }

            Unsubscribe();
        }

        private void Unsubscribe()
        {
            foreach (Cube cube in _cubes)
            {
                if (cube != null)
                {
                    cube.Hited -= OnHited;
                }
            }
        }

        //
        public void AddCubes()
        {
            _cubes = GetComponentsInChildren<Cube>();
        }
    }
}
