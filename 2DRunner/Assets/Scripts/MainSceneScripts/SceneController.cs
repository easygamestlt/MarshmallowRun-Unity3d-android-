using System.Collections;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneController : MonoBehaviour
{
    [SerializeField] private MobAdsRewarded _mobAdsRewarded;

    public float globalSpeed;

    [SerializeField] private GameObject _panelPause;
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] private Animator _tutorialAnimator;

    [SerializeField] private TMP_Text _countText;

    private bool _isPause;

    private int isFirstStart = 0;

    private void Awake()
    {
        Time.timeScale = 0.0f;
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyFirstStart))
        {
            isFirstStart = PlayerPrefs.GetInt(PlayerPrefsKeys.keyFirstStart);
            if(isFirstStart < 0 && isFirstStart > 1)
            {
                throw new ArgumentOutOfRangeException();
            }
        }
      
        if(isFirstStart == 0)
        {
            _tutorialAnimator.gameObject.SetActive(true);
            _playerAnimator.enabled = false;
            isFirstStart = 1;
            PlayerPrefs.SetInt(PlayerPrefsKeys.keyFirstStart, isFirstStart);
        }
        else if(isFirstStart == 1)
        {
            Destroy(_tutorialAnimator.gameObject);
            _playerAnimator.enabled = true;
            Time.timeScale = 1.0f;
        }
    }

    private void OnDisable()
    {
        Time.timeScale = 1.0f;
    }
    private void OnApplicationPause(bool pause)
    {
        if (_mobAdsRewarded.ExtraLife)
        {
            _playerAnimator.enabled = false;
            _panelPause.SetActive(true);
            _isPause = true;
            Time.timeScale = 0.0f;
        }
    }
    public void StopGame()
    {
        _playerAnimator.enabled = false;
        _isPause = true;
        Time.timeScale = 0.0f;
    }
    public void PlayGame()
    {
        /*_playerAnimator.enabled = true;
        _isPause = false;
        Time.timeScale = 1.0f;*/
        StartCoroutine(CountAfterPause());
    }

    public IEnumerator CountAfterPause()
    {
        _countText.gameObject.SetActive(true);
        for(int i = 3; i > 0; i--)
        {
            _countText.text = i.ToString(); 
            yield return new WaitForSecondsRealtime(1);
        }
        _playerAnimator.enabled = true;
        _isPause = false;
        Time.timeScale = 1.0f;
        _countText.gameObject.SetActive(false);
        yield break;
    }
    public bool IsPause => _isPause;
}