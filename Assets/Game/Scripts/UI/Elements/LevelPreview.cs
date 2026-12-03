using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.UI.Elements
{
    public class LevelPreview : MonoBehaviour
    {
        [SerializeField] private Transform _viewContainer;
        [SerializeField][Range(-360f, 360f)] private float _rotationSpeed = 20f;

        private LevelCubes _level;

        private void Update()
        {
            _viewContainer.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime);
        }

        public void View(LevelCubes levelPrefab)
        {
            levelPrefab.ThrowIfNull();

            if (_level != null)
            {
                _level.DestroyGameObject();
            }

            _level = levelPrefab.Instantiate(_viewContainer);
            _viewContainer.localRotation = Quaternion.identity;
        }
    }
}
