using System;
using Assets.Game.Scripts.Extensions;
using UnityEngine;

namespace Assets.Game.Scripts.Views
{
    public class LevelCubes : MonoBehaviour
    {
        [SerializeField] private Cube[] _cubes;

        public int CubesCount => _cubes.Length;

        public event Action<Vector3> CubeDestroyed;

        private void Awake()
        {
            _cubes.ForEach(cube => cube.Destroyed += OnCubeDestroyed);
        }

        private void OnDestroy()
        {
            foreach (Cube cube in _cubes)
            {
                if (cube != null)
                {
                    cube.Destroyed -= OnCubeDestroyed;
                }
            }

            CubeDestroyed = null;
        }

        private void OnCubeDestroyed(Cube cube)
        {
            cube.Destroyed -= OnCubeDestroyed;
            CubeDestroyed?.Invoke(cube.transform.position);
        }
    }
}
