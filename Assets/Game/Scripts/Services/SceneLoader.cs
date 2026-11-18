using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Game.Scripts.Enums;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class SceneLoader : IDisposable
    {
        private readonly Dictionary<GameScene, string> _loadKeys = new();

        public SceneLoader()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;

            foreach (GameScene scene in EnumExtension.GetValues<GameScene>())
            {
                _loadKeys[scene] = scene.ToString();
            }
        }

        public event Action SceneLoaded;

        public void Load(GameScene scene)
        {
            SceneManager.LoadScene(_loadKeys[scene]);
        }

        public UniTask LoadAsync(GameScene scene, CancellationToken token = default)
        {
            return SceneManager.LoadSceneAsync(_loadKeys[scene])
                .ToUniTask(cancellationToken: token);
        }

        public void Dispose()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            _loadKeys.Clear();
        }

        private void OnSceneLoaded(Scene _, LoadSceneMode _1)
        {
            SceneLoaded?.Invoke();
        }
    }
}
