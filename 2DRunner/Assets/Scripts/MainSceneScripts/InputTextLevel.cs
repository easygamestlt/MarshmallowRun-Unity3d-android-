using UnityEngine;
using TMPro;

public class InputTextLevel : MonoBehaviour
{
    [SerializeField] private Localization _localization;
    [SerializeField] private LevelData _levelData;
    [SerializeField] private LevelSystem _levelSystem;
    [SerializeField] private string _key;
    [SerializeField] private string _inputText;

    private TMP_Text _text;
    private string _newText;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }
    private void Start()
    {
        GetData();
        _text.text = _inputText + _newText;
    }
    private void GetData()
    {
        if (_key == "score")
        {
            if (_localization.currLanguage == _localization.English)
            {
                _newText = _levelData.nameLevelEng[_levelSystem.GetLevelScore()];
            }
            else if (_localization.currLanguage == _localization.Russian)
            {
                _newText = _levelData.nameLevelRus[_levelSystem.GetLevelScore()];
            }
        }
        else if (_key == "coin")
        {
            if (_localization.currLanguage == _localization.English)
            {
                _newText = _levelData.nameLevelEng[_levelSystem.GetLevelCoin()];
            }
            else if (_localization.currLanguage == _localization.Russian)
            {
                _newText = _levelData.nameLevelRus[_levelSystem.GetLevelCoin()];
            }
        }

    }
}
