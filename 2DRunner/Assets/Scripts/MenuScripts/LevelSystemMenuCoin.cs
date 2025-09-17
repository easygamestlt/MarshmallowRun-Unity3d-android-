using System;
using UnityEngine;

public class LevelSystemMenuCoin : LevelSystemMenu
{
    [SerializeField] private EconomicSystem _economicSystem;

    private float _maxCoin = 300;
    private float _minCoin;
    private void Awake()
    {
        GetData();
    }
    private void SaveData()
    {
        PlayerPrefs.SetInt(PlayerPrefsKeys.keyLevelCoin, _level);
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMinCoin, _minCoin);
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMaxCoin, _maxCoin);
    }
    private void OnDisable()
    {
        SaveData();
    }

    private void GetData()
    {
        if (PlayerPrefs.HasKey(nameLevelSystem))
            _level = PlayerPrefs.GetInt(nameLevelSystem);
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMinCoin))
            _minCoin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMinCoin);
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMaxCoin))
            _maxCoin = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMaxCoin);

    }
    private void DicreaseLevelCoin()
    {
        if (_level > 1)
        {
            _level -= 1;
            _minCoin /= 2;
            _maxCoin /= 2;
        } 
        else if (_level == 1)
        {
            _level -= 1;
            _minCoin = 0;
            _maxCoin /= 2;
        }

        if(_level < 0)
        {
            throw new ArgumentOutOfRangeException();
        }
    }

    public void CheckCoin()
    {
        while(_economicSystem.GetCoin < _minCoin)
        {
            DicreaseLevelCoin();
            WriteTxtLevel();
        }
    }
}
