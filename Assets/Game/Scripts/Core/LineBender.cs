using UnityEngine;

namespace Assets.Game.Scripts.Core
{
    [ExecuteInEditMode]
    public class LineBender : MonoBehaviour
    {
        public enum Axis { X, Y, Z }

        [Header("Настройки линии")]
        [Tooltip("Вдоль какой оси изначально выстроены кубы")]
        public Axis lineAxis = Axis.X;

        [Tooltip("Размер куба по оси построения (обычно 1)")]
        public float blockSize = 1f;

        [Header("Настройки изгиба")]
        [Range(-180f, 180f)]
        [Tooltip("Общий угол изгиба. 0 - прямая линия")]
        public float totalBendAngle = 0f;

        [Tooltip("Вокруг какой оси происходит изгиб")]
        public Axis bendAxis = Axis.Z;

        private Vector3[] _originalPositions;
        private Quaternion[] _originalRotations;

        private void OnValidate()
        {
            BendLine();
        }

        private void Start()
        {
            SaveOriginalTransforms();
            BendLine();
        }

        [ContextMenu("Запомнить текущее положение")]
        public void SaveOriginalTransforms()
        {
            int childCount = transform.childCount;
            _originalPositions = new Vector3[childCount];
            _originalRotations = new Quaternion[childCount];

            for (int i = 0; i < childCount; i++)
            {
                Transform child = transform.GetChild(i);
                _originalPositions[i] = child.localPosition;
                _originalRotations[i] = child.localRotation;
            }
        }

        public void BendLine()
        {
            int childCount = transform.childCount;

            if (childCount < 2)
            {
                return;
            }

            if (_originalPositions == null || _originalPositions.Length != childCount)
            {
                SaveOriginalTransforms();
            }

            // Векторы направлений
            Vector3 forwardDir = GetVectorFromAxis(lineAxis);
            Vector3 rotationAxis = GetVectorFromAxis(bendAxis);

            // Вектор, перпендикулярный линии и оси вращения (направление изгиба)
            Vector3 crossDir = Vector3.Cross(rotationAxis, forwardDir).normalized;

            // Определяем, в какую сторону гнуть (внутренняя сторона дуги)
            // Если угол положительный, гнем в сторону crossDir, если отрицательный - в противоположную
            Vector3 innerDir = totalBendAngle >= 0 ? crossDir : -crossDir;

            float h = blockSize * 0.5f;
            float stepAngle = totalBendAngle / (childCount - 1);

            // Начинаем с первого элемента
            Transform firstChild = transform.GetChild(0);
            firstChild.SetLocalPositionAndRotation(_originalPositions[0], _originalRotations[0]);
            firstChild.GetLocalPositionAndRotation(out Vector3 currentPos, out Quaternion currentRot);

            // Проходим по остальным кубам
            for (int i = 1; i < childCount; i++)
            {
                Transform currentChild = transform.GetChild(i);

                // 1. Находим точку "петли" (внутренний угол предыдущего куба)
                // Это центр + половина вперед + половина в сторону изгиба
                Vector3 hingePoint = currentPos + (currentRot * forwardDir * h) + (currentRot * innerDir * h);

                // 2. Поворачиваем куб
                Quaternion stepRot = Quaternion.AngleAxis(stepAngle, rotationAxis);
                currentRot *= stepRot;

                // 3. Вычисляем новый центр так, чтобы внутренний угол НОВОГО куба прилег к hingePoint
                // Формула: Центр = Точка_петли + Поворот * (Вперед * h - Внутреннее_направление * h)
                currentPos = hingePoint + currentRot * (forwardDir * h - innerDir * h);

                // Применяем
                currentChild.SetLocalPositionAndRotation(currentPos, currentRot);
            }
        }

        private Vector3 GetVectorFromAxis(Axis axis)
        {
            return axis switch
            {
                Axis.X => Vector3.right,
                Axis.Y => Vector3.up,
                Axis.Z => Vector3.forward,
                _ => Vector3.right,
            };
        }
    }
}
