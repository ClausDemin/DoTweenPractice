using DG.Tweening;
using UnityEngine;

namespace Assets.DoTweenPractice.Tweens
{
    public class Scaler: MonoBehaviour
    {
        [SerializeField] private Vector3 _target;
        [SerializeField] private float duration;
        [SerializeField] private LoopType _loopType;

        private void Start()
        {
            ChangeScale();
        }

        private void ChangeScale() 
        {
            transform.DOScale(_target, duration).SetLoops(int.MaxValue, _loopType);
        }
    }
}
