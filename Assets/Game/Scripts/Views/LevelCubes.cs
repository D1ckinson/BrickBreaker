using System;
using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Extensions;
using UnityEditor;
using UnityEditor.SceneManagement;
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

        public void ReplaceAllToCommon()
        {
            // TODO MVP-2: заменить не-CommonCube на CommonCube
            Debug.Log("ZapBricks: not implemented yet");
        }

        private void OnCubeDestroyed(Cube cube)
        {
            cube.Destroyed -= OnCubeDestroyed;
            CubeDestroyed?.Invoke(cube.transform.position);
        }

        //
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
