using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.DoTweenPractice.Tweens.TextTweens
{
    public class TextConcatenator: MonoBehaviour
    {
        [SerializeField] private Text _text;
        [SerializeField] private string _addition;
        [SerializeField] private float _duration;

        private void Start()
        {
            Concat(_addition);
        }

        private void Concat(string text) 
        {
            _text.DOText(text, _duration).SetRelative();
        }
    }
}
