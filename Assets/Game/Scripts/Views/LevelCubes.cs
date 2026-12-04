using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Assets.Game.Scripts.Views
{
    public class LevelCubes : MonoBehaviour
    {
        [SerializeField] private CommonCube _fallingCubePrefab;

        [SerializeField] private Cube[] _cubes;
        [SerializeField] private MoveComponent[] _moveComponents;

        private readonly List<Cube> _all = new();

        private bool _isUnbreakable;

        public event Action<Vector3> CubeDestroyed;

        public int CubesCount => _all.Count;

        private void OnDestroy()
        {
            foreach (Cube cube in _all)
            {
                if (cube != null)
                {
                    cube.Destroyed -= OnCubeDestroyed;
                }
            }

            _all.Clear();
            CubeDestroyed = null;
        }

        public void EnableLevel()
        {
            _cubes.ForEach(RegisterCube);
            _moveComponents.ForEach(component => component.EnableMove());
        }

        public void SetUnbreakable(bool value)
        {
            _isUnbreakable = value;

            foreach (Cube cube in _all)
            {
                if (cube != null)
                {
                    cube.SetUnbreakable(value);
                }
            }
        }

        public Cube MarkTarget()
        {
            if (_all.Count == 0)
            {
                return null;
            }

            Cube target = _all[Random.Range(0, _all.Count)];
            target.SetMarked(true);

            return target;
        }

        public void UnmarkTarget(Cube cube)
        {
            if (cube != null)
            {
                cube.SetMarked(false);
            }
        }

        public void SpawnFallingCubes(Vector3 origin, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 offset = new(
                    Random.Range(-2f, 2f),
                    Random.Range(0f, 2f),
                    Random.Range(-2f, 2f));

                CommonCube cube = Instantiate(
                    _fallingCubePrefab,
                    origin + offset,
                    Quaternion.identity,
                    transform);

                cube.SetUnbreakable(_isUnbreakable);
                cube.EnablePhysic();

                RegisterCube(cube);
            }
        }

        public void ReplaceAllToCommon()
        {
            if (_all.Count == 0)
            {
                return;
            }

            List<CubeData> replace = new();

            foreach (Cube cube in _all)
            {
                if (cube is CommonCube)
                {
                    continue;
                }

                replace.Add(new(cube));
            }

            if (replace.Count == 0)
            {
                return;
            }

            foreach (CubeData cubeData in replace)
            {
                Cube cube = cubeData.Cube;

                if (cube == null)
                {
                    continue;
                }

                cube.Destroyed -= OnCubeDestroyed;
                _all.Remove(cube);

                cube.DestroyGameObject();
            }

            foreach (CubeData cubeData in replace)
            {
                CommonCube cube = _fallingCubePrefab.Instantiate(
                    cubeData.Position,
                    cubeData.Rotation,
                    transform);

                cube.SetUnbreakable(cubeData.IsUnbreakable);
                cube.EnablePhysic();
                RegisterCube(cube);
            }
        }

        private void RegisterCube(Cube cube)
        {
            if (cube == null)
            {
                return;
            }

            _all.Add(cube);
            cube.Destroyed += OnCubeDestroyed;
            cube.EnablePhysic();
        }

        private void OnCubeDestroyed(Cube cube)
        {
            cube.Destroyed -= OnCubeDestroyed;
            _all.Remove(cube);
            CubeDestroyed?.Invoke(cube.transform.position);
        }

#if UNITY_EDITOR
        [ContextMenu(nameof(AddCubesToMoveParts))]
        public void AddCubesToMoveParts()
        {
            foreach (MovePart movePart in GetComponentsInChildren<MovePart>())
            {
                movePart.AddCubes();
            }

            EditorUtility.SetDirty(gameObject);
            PrefabStage prefabStage = PrefabStageUtility.GetCurrentPrefabStage();

            if (prefabStage != null)
            {
                EditorSceneManager.MarkSceneDirty(prefabStage.scene);
            }

            _cubes = GetComponentsInChildren<Cube>();
            _moveComponents = GetComponentsInChildren<MoveComponent>();
        }
#endif

        private readonly struct CubeData
        {
            public readonly Cube Cube;
            public readonly bool IsUnbreakable;

            public readonly Vector3 Position;
            public readonly Quaternion Rotation;

            public CubeData(Cube cube)
            {
                Cube = cube;
                IsUnbreakable = Cube.IsUnbreakable;
                Position = Cube.transform.position;
                Rotation = Cube.transform.rotation;
            }
        }
    }
}
