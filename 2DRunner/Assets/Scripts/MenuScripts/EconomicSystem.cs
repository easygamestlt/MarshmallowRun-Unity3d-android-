using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EconomicSystem : MonoBehaviour
{
    [SerializeField] private TMP_Text _coinTxt;
    [SerializeField] private TMP_Text _cointTxtShop;
    [SerializeField] private TMP_Text _bestScoreTxt;

    private float _bestScore;
    private float _coin;
    private void Awake()
    {
        GetData();       
    }
    private void Start()
    {
        SetText();
    }

    private void OnDisable()
    {
        SaveData();
        Debug.Log("SaveOndisable");
    }
    private void OnApplicationQuit()
    {
        SaveData();
        Debug.Log("SaveOnApplicaionQuit");
    }
    public void DicreaseCoin(float dicrease)
    {
        _coin -= dicrease;
        SetText();
    }

    private void SetText()
    {
        _coinTxt.text = _coin.ToString("f0");
        _cointTxtShop.text = _coinTxt.text;
        _bestScoreTxt.text = _bestScore.ToString("f0");
    }
    public void SaveData()
    {
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyCoin, _coin);
    }
    private void GetData()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyCoin))
            _coin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyCoin);
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyBestScore))
            _bestScore = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyBestScore);
    }

    public float GetCoin => _coin;
    public float GetBestScore => _bestScore;
}
