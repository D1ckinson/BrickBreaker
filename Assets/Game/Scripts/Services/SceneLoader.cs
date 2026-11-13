using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Enums;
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

            foreach (GameScene scene in Enum.GetValues(typeof(GameScene)).Cast<GameScene>())
            {
                _loadKeys[scene] = scene.ToString();
            }
        }

        public event Action SceneLoaded;

        public void Load(GameScene scene)
        {
            SceneManager.LoadScene(_loadKeys[scene]);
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
