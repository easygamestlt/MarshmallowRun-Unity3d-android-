using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CounterResult : MonoBehaviour
{
    [SerializeField] private Localization _localization;
    [SerializeField] private ScoreCounter _scoreCounter;

    [SerializeField] private TMP_Text _scoreTxt;
    [SerializeField] private TMP_Text _bestScoreTxt;
    [SerializeField] private TMP_Text _coinTxt;

    [SerializeField] private LevelData _levelDataScore;
    [SerializeField] private LevelData _levelDataCoin;
    [SerializeField] private LevelSystem _levelSystem;
    [SerializeField] private Image _imageScore;
    [SerializeField] private Image _imageCoin;

    [SerializeField] private ParticleSystem[] _blastParticle = new ParticleSystem[2];

    [SerializeField] private string _inputTextScoreEng;
    [SerializeField] private string _inputTextScoreRus;
    private string _inputTextScore;

    [SerializeField] private string _inputTextBestScoreEng;
    [SerializeField] private string _inputTextBestScoreRus;
    private string _inputTextBestScore;

    private float _num;
    private int _gain;

    private void Awake()
    {
        CheckLanguage();
    }
    private void OnEnable()
    {   
        StartCoroutine(Counter());
    }

    private void OnDisable()
    {
        DisableObjInformation();
    }
    private void CheckGain(float number)
    {
        if (number <= 1000)
            _gain = 5;
        else if (number <= 10000)
            _gain = 15;
        else if (number <= 100000)
            _gain = 25;
    }

    private void CheckLanguage()
    {
        if (_localization.currLanguage == _localization.English)
        {
            _inputTextScore = _inputTextScoreEng;
            _inputTextBestScore = _inputTextBestScoreEng;
        }   
        else if (_localization.currLanguage == _localization.Russian)
        {
            _inputTextScore = _inputTextScoreRus;
            _inputTextBestScore = _inputTextBestScoreRus;
        }
           
    }
    public IEnumerator Counter()
    {
        _scoreTxt.gameObject.SetActive(true);
        _num = _scoreCounter.GetScore();
        CheckGain(_num);
        for (int i = 0; i <= _num; i += _gain)
        {
            yield return null;
            _scoreTxt.text = _inputTextScore + i.ToString("f0");
        }
        _scoreTxt.text = _inputTextScore + _num.ToString("f0");


        _bestScoreTxt.gameObject.SetActive(true);
        _num = _scoreCounter.GetBestScore();
        CheckGain(_num);
        if ( _scoreCounter.GetScore() >= _scoreCounter.GetBestScore())
        {
            for (int i = 0; i <= _num; i += 1)
            {
                yield return null;
                _bestScoreTxt.text = _inputTextBestScore + i.ToString("f0");
            }
        }
        _bestScoreTxt.text = _inputTextBestScore + _num.ToString("f0");


        _coinTxt.gameObject.SetActive(true);
        _num = _scoreCounter.GetCurrCoin();
        CheckGain(_num);
        for (int i = 0; i <= _num; i += _gain)
        {
            yield return null;
            _coinTxt.text = i.ToString("f0");
        }
        _coinTxt.text = _num.ToString("f0");


        _imageCoin.gameObject.SetActive(true);
        _imageCoin.sprite = _levelDataCoin.spriteLevel[_levelSystem.GetLastLevelCoin];
        if (_levelSystem.GetLevelCoin() != _levelSystem.GetLastLevelCoin)
        {
            for (int i = _levelSystem.GetLastLevelCoin; i < _levelSystem.GetLevelCoin(); i++)
            {
                _imageCoin.sprite = _levelDataCoin.spriteLevel[i+1];
                _blastParticle[1].Play();
                yield return new WaitForSecondsRealtime(0.5f);
            }
        }
        _imageCoin.sprite = _levelDataCoin.spriteLevel[_levelSystem.GetLevelCoin()];


        _imageScore.gameObject.SetActive(true);
        _imageScore.sprite = _levelDataScore.spriteLevel[_levelSystem.GetLastLevelScore];
        if (_levelSystem.GetLevelScore() > _levelSystem.GetLastLevelScore)
        {
            for (int i = _levelSystem.GetLastLevelScore; i < _levelSystem.GetLevelScore(); i++)
            {
                _imageScore.sprite = _levelDataScore.spriteLevel[i+1];
                _blastParticle[0].Play();
                yield return new WaitForSecondsRealtime(0.5f);
            }
        }
        _imageScore.sprite = _levelDataScore.spriteLevel[_levelSystem.GetLevelScore()];
    }

    public void DisableObjInformation()
    {
        _scoreTxt.gameObject.SetActive(false);
        _bestScoreTxt.gameObject.SetActive(false);
        _coinTxt.gameObject.SetActive(false);
        _imageCoin.gameObject.SetActive(false);
        _imageScore.gameObject.SetActive(false);
    }
}
