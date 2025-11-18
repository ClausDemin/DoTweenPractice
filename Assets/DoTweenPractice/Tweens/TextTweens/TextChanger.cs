using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.DoTweenPractice.Tweens.TextTweens
{
    public class TextChanger : MonoBehaviour
    {
        [SerializeField] private Text _text;
        [SerializeField] private string _target;
        [SerializeField] private float _duration;
        [SerializeField] private bool _isEncrypted;

        private void Start()
        {
            ChangeText(_target);
        }

        private void ChangeText(string target)
        {
            if (_isEncrypted)
            {
                _text.DOText(_target, _duration, true, ScrambleMode.All);
            }
            else 
            {
                _text.DOText(_target, _duration);
            }
        }
    }
}
