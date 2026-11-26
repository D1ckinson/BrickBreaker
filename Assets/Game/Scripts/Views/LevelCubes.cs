using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Extensions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.Views
{
    public class LevelCubes : MonoBehaviour
    {
        [SerializeField] private Cube[] _cubes;
        [SerializeField] private CommonCube _fallingCubePrefab;

        private readonly List<Cube> _all = new();

        private bool _isUnbreakable;

        public event Action<Vector3> CubeDestroyed;

        public int CubesCount => _all.Count;

        private void Awake()
        {
            _cubes.ForEach(RegisterCube);
        }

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
            // TODO MVP-2: заменить не-CommonCube на CommonCube
            Debug.Log("ZapBricks: not implemented yet");
        }

        private void RegisterCube(Cube cube)
        {
            if (cube == null)
            {
                return;
            }

            _all.Add(cube);
            cube.Destroyed += OnCubeDestroyed;
        }

        private void OnCubeDestroyed(Cube cube)
        {
            cube.Destroyed -= OnCubeDestroyed;
            _all.Remove(cube);
            CubeDestroyed?.Invoke(cube.transform.position);
        }

        // Editor-only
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
        }
    }
}
