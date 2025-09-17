public class LevelFillPanelCoin : LevelFillPanel
{
    private void Start()
    {
        FillBar();
    }

    private void OnEnable()
    {
        FillBar();
    }
    public new void FillBar()
    {
        for (int i = 0; i < _slider.Length; i++)
        {
            _slider[i].value = _economicSystem.GetCoin;
            _handleSliderTxt[i].text = "" + _economicSystem.GetCoin.ToString("f0");

            if (_economicSystem.GetCoin >= _slider[i].maxValue || _economicSystem.GetCoin <= _slider[i].minValue)
                _handleSliderTxt[i].text = "";

            if (_economicSystem.GetCoin >= _slider[i].minValue)
                _blockObj[i].SetActive(true);
            else
                _blockObj[i].SetActive(false);
        }
    }
}
