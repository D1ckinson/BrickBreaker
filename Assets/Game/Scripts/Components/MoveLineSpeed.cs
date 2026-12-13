using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Assets.Game.Scripts.Components
{
    public class MoveLineSpeed : MoveComponent
    {
        private const float ArriveDistance = 0.001f;

        [SerializeField][Min(0f)] private float _moveDelay = 1f;
        [SerializeField][Min(0.1f)] private float _moveSpeed = 2f;

        [SerializeField] private Vector3 _movePoint;
        [SerializeField] private Vector3 _startPoint;
        [SerializeField] private bool _useCustomStartPoint;

        //
#if UNITY_EDITOR
        [ContextMenu("Migrate")]
        public void Migrate()
        {
            if (TryGetComponent(out MoveLine line) == false)
            {
                return;
            }

            Undo.RecordObject(this, "Migrate from MoveLine");

            SerializedObject source = new(line);
            _movePoint = source.FindProperty("_movePoint").vector3Value;
            _startPoint = source.FindProperty("_startPoint").vector3Value;
            _useCustomStartPoint = source.FindProperty("_useCustomStartPoint").boolValue;
            _moveDelay = source.FindProperty("_moveDelay").floatValue;

            EditorUtility.SetDirty(this);
        }
#endif

        private Vector3 _currentTarget;
        private float _delayTimer;
        private bool _isMoving;
        private bool _goingToMovePoint;

        private void Awake()
        {
            if (_useCustomStartPoint == false)
            {
                _startPoint = transform.localPosition;
            }
        }

        public override void EnableMove()
        {
            _isMoving = true;
            _delayTimer = _moveDelay;

            if (_useCustomStartPoint)
            {
                _currentTarget = _startPoint;
                _goingToMovePoint = false;
            }
            else
            {
                _currentTarget = _movePoint;
                _goingToMovePoint = true;
            }
        }

        private void Update()
        {
            if (_isMoving == false)
            {
                return;
            }

            if (_delayTimer > 0f)
            {
                _delayTimer -= Time.deltaTime;

                return;
            }

            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                _currentTarget,
                _moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.localPosition, _currentTarget) < ArriveDistance)
            {
                transform.localPosition = _currentTarget;
                SwitchTarget();
            }
        }

        private void SwitchTarget()
        {
            _delayTimer = _moveDelay;

            if (_goingToMovePoint)
            {
                _currentTarget = _startPoint;
                _goingToMovePoint = false;
            }
            else
            {
                _currentTarget = _movePoint;
                _goingToMovePoint = true;
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;

            foreach (Transform child in transform)
            {
                foreach (Transform child2 in child)
                {
                    Vector3 childOffset = child2.position - transform.position;
                    Vector3 worldCurrent = child2.position;
                    worldCurrent.y = 1f;

                    Vector3 pointA = _useCustomStartPoint
                        ? (transform.parent != null ? transform.parent.TransformPoint(_startPoint) : _startPoint) + childOffset
                        : worldCurrent;
                    pointA.y = 1f;

                    Vector3 pointB = _useCustomStartPoint
                        ? (transform.parent != null ? transform.parent.TransformPoint(_movePoint) : _movePoint) + childOffset
                        : _movePoint + worldCurrent;
                    pointB.y = 1f;

                    if (_useCustomStartPoint)
                    {
                        Gizmos.color = Color.yellow;
                        Gizmos.DrawSphere(worldCurrent, 0.15f);
                        Gizmos.DrawLine(worldCurrent, pointA);
                    }

                    Gizmos.color = Color.red;
                    Gizmos.DrawSphere(pointA, 0.2f);
                    Gizmos.DrawSphere(pointB, 0.2f);
                    Gizmos.DrawLine(pointA, pointB);
                }
            }
        }
    }
}
