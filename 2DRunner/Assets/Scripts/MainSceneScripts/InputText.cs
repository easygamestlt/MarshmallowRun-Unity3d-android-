using System.Collections;
using UnityEngine;
using TMPro;

public class InputText : MonoBehaviour
{
    [SerializeField] private Localization _localization;
    [SerializeField] private ScoreCounter _scoreCounter;

    [SerializeField] private string _inputTextEng;
    [SerializeField] private string _inputTextRus;

    public enum Key : int
    {
        CurrentCoin,
        CurrentScore,
        BestScore
    }
    public Key _key;

    private TMP_Text _text;
    private float num;
    private string _inputText;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        
    }
    private void Start()
    {
        GetData();
        CheckLanguage();
        _text.text = _inputText + num.ToString("f0");
    }

    private void OnEnable()
    {
        if(_inputText != null)
        {
            GetData();
            _text.text = _inputText + num.ToString("f0");
        }
    }
    private void GetData()
    {
        if (_key == Key.CurrentScore)
            num = _scoreCounter.GetScore();
        else if (_key == Key.CurrentCoin)
            num = _scoreCounter.GetCurrCoin();
        else if (_key == Key.BestScore)
            num = _scoreCounter.GetBestScore();
    }

    public void UpdateText()
    {
        GetData();
        _text.text = _inputText + num.ToString("f0");
    }
    private void CheckLanguage()
    {
        if (_localization.currLanguage == _localization.English)
            _inputText = _inputTextEng;
        else if (_localization.currLanguage == _localization.Russian)
            _inputText = _inputTextRus;
    }
}
