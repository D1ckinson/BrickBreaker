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
        private readonly List<Cube> _breakableCubes = new();

        [SerializeField] private CommonCube _fallingCubePrefab;

        [SerializeField] private List<Cube> _cubes;
        [SerializeField] private PaddleMimic[] _mimics;
        [SerializeField] private MoveComponent[] _moveComponents;

        private bool _isUnbreakable;

        public event Action<Vector3> CubeDestroyed;

        public int CubesCount => _breakableCubes.Count;

        private void OnDestroy()
        {
            foreach (Cube cube in _cubes)
            {
                if (cube != null)
                {
                    cube.Destroyed -= OnCubeDestroyed;
                }
            }

            _breakableCubes.Clear();
            _cubes.Clear();
            CubeDestroyed = null;
        }

        public void EnableLevel(Paddle paddle)
        {
            _cubes.ForEach(RegisterCube);
            _mimics.ForEach(mimic => mimic.Mimic(paddle));
            _moveComponents.ForEach(component => component.EnableMove());
        }

        public void SetUnbreakable(bool value)
        {
            _isUnbreakable = value;
            _breakableCubes.Clear();

            foreach (Cube cube in _cubes)
            {
                if (cube == null)
                {
                    continue;
                }

                cube.SetUnbreakable(value);

                if (!value)
                {
                    _breakableCubes.Add(cube);
                }
            }
        }

        public Cube MarkTarget()
        {
            if (_breakableCubes.Count == 0)
            {
                return null;
            }

            Cube target = _breakableCubes[Random.Range(0, _breakableCubes.Count)];
            target.SetMarked(true);

            return target;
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

                _cubes.Add(cube);
                RegisterCube(cube);
            }
        }

        public void ReplaceAllToCommon()
        {
            if (_cubes.Count == 0)
            {
                return;
            }

            List<CubeData> replace = new();

            foreach (Cube cube in _cubes)
            {
                if (cube == null || cube is CommonCube)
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
                _breakableCubes.Remove(cube);
                _cubes.Remove(cube);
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

                _cubes.Add(cube);
                RegisterCube(cube);
            }
        }

        private void RegisterCube(Cube cube)
        {
            if (cube == null)
            {
                return;
            }

            cube.Destroyed += OnCubeDestroyed;

            if (cube.IsStartPhysicEnabled)
            {
                cube.EnablePhysic();
            }

            if (cube.IsUnbreakable == false)
            {
                _breakableCubes.Add(cube);
            }
        }

        private void OnCubeDestroyed(Cube cube)
        {
            cube.Destroyed -= OnCubeDestroyed;
            _breakableCubes.Remove(cube);
            _cubes.Remove(cube);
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

            _cubes = new List<Cube>(GetComponentsInChildren<Cube>());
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
