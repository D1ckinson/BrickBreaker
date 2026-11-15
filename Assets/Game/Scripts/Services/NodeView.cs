using UnityEngine;

namespace Assets.Game.Scripts.Services
{
    public class NodeView : MonoBehaviour
    {
        [SerializeField] private Renderer[] _materials;
        [SerializeField] private LineRenderer _linePrefab; // Префаб линии

        [field: SerializeField] public Transform TopBlock { get; private set; }
        [field: SerializeField] public Transform BottomBlock { get; private set; }

        public void SetCompletedState(bool isCompleted)
        {
            // Тут логика перекраски кубика (например, смена материала)
            // _materials[0] = isCompleted ? completedMat : defaultMat;
        }

        public NodeView AddNeighbor(NodeView neighbor, Color color, float lineOffset)
        {
            if (_linePrefab == null) return this;

            LineRenderer line = Instantiate(_linePrefab, transform.parent);
            line.positionCount = 2;

            // Берем позиции из нижней точки текущего и верхней точки соседа
            // + lineOffset для отступа (чтобы линия не входила в куб)
            Vector3 startPos = BottomBlock.position;
            Vector3 endPos = neighbor.TopBlock.position;

            // Применяем отступ (lineOffset)
            Vector3 direction = (endPos - startPos).normalized;
            line.SetPosition(0, startPos + direction * lineOffset);
            line.SetPosition(1, endPos - direction * lineOffset);

            line.startColor = color;
            line.endColor = color;

            return this;
        }
    }
}
