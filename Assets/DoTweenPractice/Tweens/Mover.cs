using UnityEngine;
using DG.Tweening;

namespace Assets.DoTweenPractice.Tweens
{
    public class Mover : MonoBehaviour
    {
        [SerializeField] private Vector3 _target;
        [SerializeField] private float _speed;

        [SerializeField] private LoopType _loopType;

        private void Start()
        {
            Move();
        }

        private void Move()
        {
            float duration = (_target - transform.position).magnitude / _speed;

            transform.DOMove(_target, duration).SetLoops(int.MaxValue, _loopType);
        }
    }
}