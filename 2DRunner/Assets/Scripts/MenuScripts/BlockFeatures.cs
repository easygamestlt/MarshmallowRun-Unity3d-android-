using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BlockFeatures : MonoBehaviour
{
    [SerializeField] private AbilityData _abilityData;
    [SerializeField] private Localization _localization;
    [SerializeField] private LevelSystemMenuCoin _levelSystemMenuCoin;
    [SerializeField] private EconomicSystem _economicSystem;

    [SerializeField] private Image _imageFill;
    [SerializeField] private Button _buyButt;
    [SerializeField] private TMP_Text _costTxt;
    [SerializeField] private TMP_Text _levelTxt;
    [SerializeField] private float _cost;

    private int _levelImprovement = 0;
    private string _additionalText;
    private readonly string textRus = "Уровень: ";
    private readonly string textEng = "Level: ";

    private void Awake()
    {    
        GetData();
    }
    private void Start()
    {
        _costTxt.text = _cost.ToString();
        _levelTxt.text = _additionalText + _levelImprovement.ToString();
        _imageFill.fillAmount = _levelImprovement / 5.0f;
    }

    private void Update()
    {
        CheckBuyButton(_buyButt);
    }
    private void OnEnable()
    {
        if (_localization.currLanguage == _localization.English)
            _additionalText = textEng;
        else if (_localization.currLanguage == _localization.Russian)
            _additionalText = textRus;

        _levelTxt.text = _additionalText + _levelImprovement.ToString();
    }
    private void OnDisable()
    {
        SaveData();
    }
    public void BuyImprovement()
    {
        if (_economicSystem.GetCoin >= _cost && _levelImprovement <= 5)
        {
            _economicSystem.DicreaseCoin(_cost);
            _economicSystem.SaveData();

            _cost *= 2;
            _abilityData.timeAbility += 5;
            _levelImprovement += 1;
            _imageFill.fillAmount += 0.2f;

            _levelSystemMenuCoin.CheckCoin();
            _levelSystemMenuCoin.SpriteChanger(_levelSystemMenuCoin.LevelData.spriteLevel);

            _costTxt.text = _cost.ToString();
            _levelTxt.text = _additionalText + _levelImprovement.ToString();

        }
    }
    private void CheckBuyButton(Button butt)
    {
        if (_economicSystem.GetCoin < _cost && _levelImprovement < 5)
            butt.interactable = false;
    }
    private void SaveData()
    {
        PlayerPrefs.SetFloat(PlayerPrefsKeys.preKeyCost + gameObject.tag, _cost);
        PlayerPrefs.SetInt(PlayerPrefsKeys.preKeylevelImprovement + gameObject.tag, _levelImprovement);
    }

    private void GetData()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.preKeyCost + gameObject.tag))
            _cost = PlayerPrefs.GetFloat(PlayerPrefsKeys.preKeyCost + gameObject.tag);

        if (PlayerPrefs.HasKey(PlayerPrefsKeys.preKeylevelImprovement + gameObject.tag))
            _levelImprovement = PlayerPrefs.GetInt(PlayerPrefsKeys.preKeylevelImprovement + gameObject.tag);
    }
    public string GetTag() { return gameObject.tag; }
}
