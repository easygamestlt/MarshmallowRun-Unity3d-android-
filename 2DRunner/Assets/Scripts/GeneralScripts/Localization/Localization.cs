using UnityEngine;
using UnityEngine.UI;
public class Localization : MonoBehaviour
{
    public enum Language: int
    {
        English = 0,
        Russian = 1,
    }

    public Language currLanguage;
    public Language English => Language.English;
    public Language Russian => Language.Russian;

    [SerializeField] private Button buttonEng;
    [SerializeField] private Button buttonRus;
    [SerializeField] private TranslateText[] _translateText;
    [SerializeField] private LevelSystemMenu _levelSystemMenu;
    [SerializeField] private LevelSystemMenuCoin _levelSystemMenuCoin;

    private void Awake()
    {
        GetData();

        if(currLanguage == English && buttonEng != null && buttonRus != null)
        {
            buttonEng.interactable = false;
            buttonRus.interactable = true;
        }
        else if(currLanguage == Russian && buttonEng != null && buttonRus != null)
        {
            buttonEng.interactable = true;
            buttonRus.interactable = false;
        }

    }
    private void OnDisable()
    {
        SaveData();
    }
    public void ChangeLanguage()
    {
        if (currLanguage == Language.English)
            currLanguage = Language.Russian;
        else if(currLanguage == Language.Russian)
            currLanguage = Language.English;

        _levelSystemMenu.WriteTxtLevel();
        _levelSystemMenuCoin.WriteTxtLevel();
        for(int i = 0; i < _translateText.Length; i++)
        {
            _translateText[i].Translate();
        }
        SaveData();
    }

    private void GetData()
    {
        if (PlayerPrefs.HasKey("language"))
        {
            if (PlayerPrefs.GetInt("language") == 0)
            {
                currLanguage = Language.English;
            }
            else if(PlayerPrefs.GetInt("language") == 1)
            {
                currLanguage = Language.Russian;
            }

        }
        else
        {
            if (Application.systemLanguage.ToString() == "English")
            {
                currLanguage = Language.English;
            }
            else if (Application.systemLanguage.ToString() == "Russian")
            {
                currLanguage = Language.Russian;
            }
        }
    }
    private void SaveData()
    {
        if (currLanguage == Language.English)
            PlayerPrefs.SetInt("language", 0);
        else
            PlayerPrefs.SetInt("language", 1);
    }

}
