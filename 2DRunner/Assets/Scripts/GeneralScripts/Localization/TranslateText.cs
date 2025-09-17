using UnityEngine;
using TMPro;
public class TranslateText : MonoBehaviour
{
    [SerializeField] private Localization _localization;
    [SerializeField] private string _englishVersionText;
    [SerializeField] private string _russianVersionText;

    private TMP_Text _textUI;
    private void Awake()
    {
        _textUI = GetComponent<TMP_Text>();
    }
    private void Start()
    {
        Translate();
    }

    private void OnEnable()
    {
        Translate();
    }
    public void Translate()
    {
        if (_localization.currLanguage == _localization.English)
            _textUI.text = _englishVersionText;
        else if (_localization.currLanguage == _localization.Russian)
            _textUI.text = _russianVersionText;
    }
}
