using UnityEngine;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    [SerializeField] private LevelSystem _levelSystem;
    [SerializeField] private ScoreCounter _scoreCounter;

    [SerializeField] private Slider _slider;
    [SerializeField] private string _nameBar;
    private void Start()
    {
        SetValue();
    }

    private void Update()
    {
        if ((_nameBar == "score") && (_scoreCounter.GetScore() >= _scoreCounter.GetBestScore()))
        {
            _slider.value = _scoreCounter.GetScore();
        }
        else if (_nameBar == "coin")
        {
            _slider.value = _scoreCounter.GetCurrCoin() + _scoreCounter.GetCoin();
        }

        if (_slider.value >= _slider.maxValue)
        {
            SetValue();
        }
    }

    private void SetValue()
    {
        if (_nameBar == "score")
        {
            _slider.maxValue = _levelSystem.GetMaxScore();
            _slider.minValue = _levelSystem.GetMinScore();
            _slider.value = _scoreCounter.GetBestScore();
        }
        else if (_nameBar == "coin")
        {
            _slider.maxValue = _levelSystem.GetMaxCoin();
            _slider.minValue = _levelSystem.GetMinCoin();
            _slider.value = _scoreCounter.GetCoin();
        }
    }
}
