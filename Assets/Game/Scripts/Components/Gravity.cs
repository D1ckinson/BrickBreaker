using System.Collections.Generic;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Components
{
    public class Gravity : MonoBehaviour
    {
        [SerializeField][Min(0f)] private float _pullStrength = 3f;

        private readonly List<BallData> _balls = new();

        private void Awake()
        {
            enabled = false;
        }

        private void OnDisable()
        {
            _balls.Clear();
        }

        private void OnTriggerEnter(Collider other)
        {
            other.ThrowIfNull();

            if (other.TryGetComponent(out Ball ball) &&
                other.TryGetComponent(out Rigidbody rigidbody))
            {
                _balls.Add(new(ball, rigidbody));
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out Ball ball) == false)
            {
                return;
            }

            for (int i = _balls.Count - 1; i >= 0; i--)
            {
                if (_balls[i].Ball == ball)
                {
                    _balls.RemoveAt(i);

                    break;
                }
            }
        }

        private void FixedUpdate()
        {
            for (int i = _balls.Count - 1; i >= 0; i--)
            {
                BallData ballData = _balls[i];

                if (ballData.Ball == null || ballData.Rigidbody == null)
                {
                    _balls.RemoveAt(i);

                    continue;
                }

                Vector3 direction = transform.position - ballData.Ball.transform.position;

                if (direction.sqrMagnitude < 0.0001f)
                {
                    continue;
                }

                if (Vector3.Dot(direction, ballData.Rigidbody.velocity) > 0f)
                {
                    ballData.Ball.Steer(direction, _pullStrength, Time.fixedDeltaTime);
                }
            }
        }

        private readonly struct BallData
        {
            public readonly Ball Ball;
            public readonly Rigidbody Rigidbody;

            public BallData(Ball ball, Rigidbody rigidbody)
            {
                Ball = ball;
                Rigidbody = rigidbody;
            }
        }
    }
}
