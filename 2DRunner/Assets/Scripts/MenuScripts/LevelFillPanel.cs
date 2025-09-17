using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelFillPanel : MonoBehaviour
{
    public EconomicSystem _economicSystem;

    public Slider[] _slider;
    public TMP_Text[] _handleSliderTxt;
    public GameObject[] _blockObj;

    public string _nameLevelSystem;
    private void Start()
    {
        FillBar();
    }

    private void OnEnable()
    {
        FillBar();
    }
    public virtual void FillBar()
    {
        for (int i = 0; i < _slider.Length; i++)
        {
            _slider[i].value = _economicSystem.GetBestScore;
            _handleSliderTxt[i].text ="" + _economicSystem.GetBestScore.ToString("f0");

            if (_economicSystem.GetBestScore >= _slider[i].maxValue || _economicSystem.GetBestScore <= _slider[i].minValue)
                _handleSliderTxt[i].text = "";

            if (_economicSystem.GetBestScore >= _slider[i].minValue)
                _blockObj[i].SetActive(true);
            else
                _blockObj[i].SetActive(false);
        }
    }
}
