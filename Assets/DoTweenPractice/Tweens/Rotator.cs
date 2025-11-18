using DG.Tweening;
using UnityEngine;

namespace Assets.DoTweenPractice.Tweens
{
    public class Rotator: MonoBehaviour
    {
        [SerializeField] private float _duration;
        [SerializeField] private Vector3 _target;
        [SerializeField] private LoopType _loopType;

        private void Start()
        {
            Rotate();
        }

        private void Rotate() 
        {
            Quaternion target = Quaternion.Euler(_target.x, _target.y, _target.z);

            transform.DORotateQuaternion(target, _duration).SetLoops(int.MaxValue, _loopType);
        }
    }
}
