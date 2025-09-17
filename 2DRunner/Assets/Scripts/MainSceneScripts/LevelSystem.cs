using UnityEngine;
using UnityEngine.UI;

public class LevelSystem : MonoBehaviour
{
    [SerializeField] private LevelData _levelDataScore;
    [SerializeField] private LevelData _levelDataCoin;

    [SerializeField] private ScoreCounter _scoreCounter;

    [SerializeField] private Image _imageScore;
    [SerializeField] private Image _imageCoin;
    [SerializeField] private Image _imageScoreEnd;
    [SerializeField] private Image _imageCoinEnd;

    private float _maxScore = 3000;
    private float _maxCoin = 300;
    private float _minScore = 0;
    private float _minCoin = 0;
    private float _coin;
    
    private int _levelCoin = 0;
    private int _levelScore = 0;

    private int _lastLevelCoin = 0;
    private int _lastLevelScore = 0;

    private float _gain = 4000;

    private void Awake()
    {
        GetData();
        _lastLevelCoin = _levelCoin;
        _lastLevelScore = _levelScore;
    }
    private void Start()
    {
        CheckLevelCoin();
        SpriteChanger(_levelDataCoin.spriteLevel, _imageCoin, _imageCoinEnd, _levelCoin);
        SpriteChanger(_levelDataScore.spriteLevel, _imageScore, _imageScoreEnd, _levelScore);
    }
    public void CheckLevelCoin()
    {
        if ((_scoreCounter.GetCurrCoin() + _coin) >= _maxCoin && _levelCoin < 9)
        {
            LevelUpCoin();
            SpriteChanger(_levelDataCoin.spriteLevel, _imageCoin, _imageCoinEnd, _levelCoin);
        }
    }
    public void CheckLevelScore()
    {
        if (_scoreCounter.GetScore() >= _maxScore && _levelScore < 9)
        {
            LevelUpScore();
            SpriteChanger(_levelDataScore.spriteLevel, _imageScore, _imageScoreEnd, _levelScore);
        }
    }
    private void LevelUpCoin()
    {
        _minCoin = _maxCoin;
        _levelCoin += 1;
        _maxCoin *= 2;
        _scoreCounter.CheckFactorScore();
    }
    private void LevelUpScore()
    {
        _minScore = _maxScore; //Изменено:  (_maxScore += _gain;) стояло ниже (_gain += 1000;) этой строчки
        _maxScore += _gain;
        _gain += 1000;
        _levelScore += 1;
    }
    private void SpriteChanger(Sprite[] spriteArray, Image image , Image imageEnd ,int level)
    {
        image.sprite = spriteArray[level];
        imageEnd.sprite = spriteArray[level + 1];
    }
    public void SaveDataLevel()
    {
        PlayerPrefs.SetInt(PlayerPrefsKeys.keyLevelCoin, _levelCoin);
        PlayerPrefs.SetInt(PlayerPrefsKeys.keyLevelScore, _levelScore);

        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMaxCoin, _maxCoin);
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMinCoin, _minCoin);
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMaxScore, _maxScore);
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMinScore, _minScore);
    }
    private void GetData()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyLevelCoin))
            _levelCoin = PlayerPrefs.GetInt(PlayerPrefsKeys.keyLevelCoin);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyLevelScore))
            _levelScore = PlayerPrefs.GetInt(PlayerPrefsKeys.keyLevelScore);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMaxCoin))
            _maxCoin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMaxCoin);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMaxScore))
            _maxScore = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMaxScore);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyCoin))
            _coin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyCoin);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMinScore))
            _minScore = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMinScore);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMinCoin))
            _minCoin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMinCoin);
    }
    public float GetMaxCoin() { return _maxCoin; }
    public float GetMinCoin() { return _minCoin; }
    public float GetMaxScore() { return _maxScore; }
    public float GetMinScore() { return _minScore; }
    public int GetLevelCoin() { return _levelCoin; }
    public int GetLevelScore() { return _levelScore; }
    public int GetLastLevelScore => _lastLevelScore;
    public int GetLastLevelCoin => _lastLevelCoin;
}