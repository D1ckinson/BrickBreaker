using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    [RequireComponent(typeof(Rigidbody))]
    public class MirrorPaddleSync : MonoBehaviour
    {
        private Transform _mainPaddleTransform;
        private Rigidbody _rigidbody;
        private float _centerX;
        private float _lockZMin;
        private float _lockZMax;

        public void Initialize(Paddle mainPaddle, Vector2 lockX, Vector2 lockZ)
        {
            _mainPaddleTransform = mainPaddle.transform;
            _rigidbody = GetComponent<Rigidbody>();

            // Вычисляем центр поля по X (та же формула, что и в PaddleController для инверсии)
            _centerX = (lockX.x + lockX.y) * 0.5f;
            _lockZMin = lockZ.x;
            _lockZMax = lockZ.y;

            // Отключаем лишние компоненты у зеркальной платформы, чтобы она только отбивала мяч
            var weapon = GetComponent<Weapon>(); // Уточни неймспейс Weapon, если он другой
            if (weapon != null) weapon.enabled = false;

            var gravity = GetComponent<Gravity>();
            if (gravity != null) gravity.enabled = false;
        }

        private void FixedUpdate()
        {
            if (_mainPaddleTransform == null) return;

            // Текущая позиция главной платформы (она уже ограничена контроллером)
            Vector3 mainPos = _mainPaddleTransform.position;

            // Зеркалим позицию по X относительно центра
            float mirrorX = (2f * _centerX) - mainPos.x;

            // Z оставляем таким же (или тоже можно зеркалить, если нужно, но обычно зеркалят только X)
            float mirrorZ = Mathf.Clamp(mainPos.z, _lockZMin, _lockZMax);

            Vector3 targetPosition = new Vector3(mirrorX, mainPos.y, mirrorZ);

            // Двигаем через физику, чтобы не было коллизий и дерганий
            _rigidbody.MovePosition(targetPosition);
        }
    }
}
