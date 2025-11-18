using DG.Tweening;
using UnityEngine;

namespace Assets.DoTweenPractice.Tweens
{
    [RequireComponent(typeof(MeshRenderer))]
    public class ColorChanger : MonoBehaviour
    {
        [SerializeField] private Color32 _target;
        [SerializeField] private float _duration;
        [SerializeField] private LoopType _loopType;

        private MeshRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
        }

        private void Start()
        {
            Change();
        }

        private void Change() 
        {
            _renderer.material.DOColor(_target, _duration).SetLoops(int.MaxValue, _loopType);
        }
    }
}