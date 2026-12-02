using System.Collections.Generic;
using Assets.Game.Scripts.Extensions;
using UnityEngine;

namespace Assets.Game.Scripts.MenuWaveLogic
{
    public class MenuWave : MonoBehaviour
    {
        private const float FallbackCellSize = 1f;

        [SerializeField][Range(2, 40)] private int _gridSize = 10;
        [SerializeField][Range(0.8f, 1.5f)] private float _spacePadding = 1.05f;

        [SerializeField] private Transform[] _prefabs;
        [SerializeField] private WaveGenerator _waveGenerator = new();

        private Transform[] _cubes;
        private Vector3[] _basePositions;

        private float _spacing;
        private float _extent;

        private void Start()
        {
            if (_prefabs == null || _prefabs.Length == 0)
            {
                enabled = false;

                return;
            }

            _spacing = ComputeSpacing();
            _extent = (_gridSize - 1) * 0.5f * _spacing;

            int cellCount = _gridSize * _gridSize;
            _cubes = new Transform[cellCount];
            _basePositions = new Vector3[cellCount];

            for (int x = 0; x < _gridSize; x++)
            {
                for (int z = 0; z < _gridSize; z++)
                {
                    int index = x + (z * _gridSize);
                    Transform cube = _prefabs[Random.Range(0, _prefabs.Length)].Instantiate(this);

                    Vector3 position = new(-_extent + (x * _spacing), 0f, -_extent + (z * _spacing));
                    cube.SetLocalPositionAndRotation(position, Quaternion.identity);

                    _cubes[index] = cube;
                    _basePositions[index] = position;
                }
            }

            _waveGenerator.Initialize(_extent, Time.time);
        }

        private void Update()
        {
            float time = Time.time;
            _waveGenerator.Update(time);

            IReadOnlyList<Wave> waves = _waveGenerator.ActiveWaves;

            for (int i = 0; i < _cubes.Length; i++)
            {
                float totalOffsetY = 0f;
                Vector3 basePosition = _basePositions[i];

                for (int j = 0; j < waves.Count; j++)
                {
                    Wave wave = waves[j];
                    float distance = Vector3.Distance(basePosition, wave.Origin);
                    float localTime = time - wave.StartTime - (distance / wave.Speed);

                    if (localTime < 0f)
                    {
                        continue;
                    }

                    float envelope = Mathf.Exp(-localTime * wave.Decay);
                    totalOffsetY += Mathf.Sin(localTime * wave.Frequency) * wave.Amplitude * envelope;
                }

                Vector3 position = basePosition;
                position.y = totalOffsetY;
                _cubes[i].localPosition = position;
            }
        }

        private float ComputeSpacing()
        {
            float maxDimension = 0f;

            foreach (Transform prefab in _prefabs)
            {
                if (prefab == null)
                {
                    continue;
                }

                Transform probe = prefab.Instantiate();
                Renderer[] renderers = probe.GetComponentsInChildren<Renderer>();

                if (renderers.Length > 0)
                {
                    Bounds bounds = renderers[0].bounds;

                    for (int i = 1; i < renderers.Length; i++)
                    {
                        bounds.Encapsulate(renderers[i].bounds);
                    }

                    maxDimension = Mathf.Max(maxDimension, bounds.size.x, bounds.size.z);
                }

                probe.DestroyGameObject();
            }

            return (maxDimension > 0f ? maxDimension : FallbackCellSize) * _spacePadding;
        }
    }
}
