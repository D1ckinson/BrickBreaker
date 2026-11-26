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
            foreach (Cube cube in _cubes)
            {
                cube.Hited += OnHited;
                cube.Destroyed += OnDestroyed;
            }
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void OnHited()
        {
            foreach (Cube cube in _cubes)
            {
                if (cube != null)
                {
                    ActivateCube(cube);
                }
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
                    cube.Destroyed -= OnDestroyed;
                }
            }
        }

        private void OnDestroyed(Cube calledCube)
        {
            foreach (Cube cube in _cubes)
            {
                if (cube != null && cube != calledCube)
                {
                    ActivateCube(cube);
                }
            }
        }

        private void ActivateCube(Cube cube)
        {
            cube.SetParent();
            cube.EnablePhysic();
        }

        //
        public void AddCubes()
        {
            _cubes = GetComponentsInChildren<Cube>();
        }
    }
}
