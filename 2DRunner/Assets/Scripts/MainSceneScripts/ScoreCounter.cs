using System.Collections;
using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
    [HideInInspector] public float gain = 1;

    [SerializeField] private LevelSystem _levelSystem;
    [SerializeField] private CloudsSpeed _cloudsSpeed;
    [SerializeField] private SceneController _sceneController;

    [SerializeField] private InputText _inputTextCoin;
    [SerializeField] private InputText _inputTextScore;

    [SerializeField] private Animator animatorPlayer;
    [SerializeField] private Animator animatorScoreTxt;

    [SerializeField] private TMP_Text _bestScoreTxt;
    [SerializeField] private TMP_Text _factorScoreTxt;

    private float _currScore;
    private float _currCoin;
    private float _coin;
    private float _bestScore;

    private float _gainScore = 20;

    private void Awake()
    {
        GetData();
    }

    private void Start()
    {
        CheckFactorScore();
        StartCoroutine(IncreaseSpeed());
    }
    private void Update()
    {
        _currScore += Time.deltaTime * _gainScore;
        _inputTextScore.UpdateText();

        _levelSystem.CheckLevelScore();

        if (_currScore >= _bestScore || _bestScore == 0)
            _bestScoreTxt.gameObject.SetActive(false);
    } 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == GameTags.coinTag)
        {
            _currCoin += gain;
            _inputTextCoin.UpdateText();
            _levelSystem.CheckLevelCoin();
            animatorPlayer.SetTrigger("Taken");
            animatorScoreTxt.SetTrigger("Taken");
        }
    }

    public void SetNewBestScore()
    {
        if (_currScore > _bestScore)
            _bestScore = _currScore;
    }

    public void SetLoseData()
    {
        SaveData();
    }

    public void CheckFactorScore()
    {
        _factorScoreTxt.text = "x" + 1;
        if (_levelSystem.GetLevelCoin() != 0)
        {
            _gainScore = 20;

            if (_levelSystem.GetLevelCoin() < 4)
            {
                _gainScore *= 2;
                _factorScoreTxt.text = "x" + 2;
            }
            else if (_levelSystem.GetLevelCoin() < 6)
            {
                _gainScore *= 3;
                _factorScoreTxt.text = "x" + 3;
            }
            else if (_levelSystem.GetLevelCoin() < 8)
            {
                _gainScore *= 4;
                _factorScoreTxt.text = "x" + 4;
            }
            else if (_levelSystem.GetLevelCoin() < 10)
            {
                _gainScore *= 5;
                _factorScoreTxt.text = "x" + 5;
            }
        }
    }
    private void SaveData()
    {
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyCoin, _currCoin + _coin);
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyBestScore, _bestScore);
    }
    private void GetData()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyBestScore))
            _bestScore = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyBestScore);
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyCoin))
            _coin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyCoin);
    }

    public IEnumerator IncreaseSpeed()
    {
        while (_sceneController.globalSpeed <= 18)
        {
            yield return new WaitForSeconds(40);
            _sceneController.globalSpeed *= 1.1f;
            _cloudsSpeed.ChangeSpeedCloud(0.15f);
        }
    }

    public float GetCurrCoin(){ return _currCoin; }
    public float GetScore(){ return _currScore; }
    public float GetBestScore() { return _bestScore; }
    public float GetCoin() { return _coin; }
}
