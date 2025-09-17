using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSystemMenu : MonoBehaviour
{
    [HideInInspector] public int _level = 0;
    public string nameLevelSystem;

    [SerializeField] private LevelData _levelData;
    [SerializeField] private Localization _localization;

    public LevelData LevelData => _levelData;

    [SerializeField] private TMP_Text _levelTxt;
    [SerializeField] private Image _imageIcon;

    private void Awake()
    {
        GetData();
    }
    private void Start()
    {
        WriteTxtLevel();
        SpriteChanger(_levelData.spriteLevel);
    }
    public void WriteTxtLevel()
    {
        if (_localization.currLanguage == _localization.English)
            _levelTxt.text = _levelData.nameLevelEng[_level];
        else if (_localization.currLanguage == _localization.Russian)
            _levelTxt.text = _levelData.nameLevelRus[_level];
    }
    public void SpriteChanger(Sprite[] spriteArray)
    {
        _imageIcon.sprite = spriteArray[_level];
    }
    private void GetData()
    {
        if (PlayerPrefs.HasKey(nameLevelSystem))
            _level = PlayerPrefs.GetInt(nameLevelSystem);
    }
    public float GetLevel() => _level;
}