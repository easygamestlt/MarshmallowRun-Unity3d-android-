using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;

public class MobAdsSimple : MonoBehaviour
{
    [SerializeField] private Animator _fadeAnimator;

    private string _fadeTrigger;

    private InterstitialAd interstitialAd;

#if UNITY_ANDROID
    private const string interstitialUnitId = "ca-app-pub-4919862856430981/7644973264"; //реальный айди
#elif UNITY_IPHONE
    private const string interstitialUnitId = "";
#else
    private const string interstitialUnitId = "unexpected_platform";
#endif
    private void OnEnable()
    {
        this.interstitialAd = new InterstitialAd(interstitialUnitId);

        this.interstitialAd.OnAdClosed += HandleOnAdClosed;
        this.interstitialAd.OnAdFailedToLoad += HandleOnAdFailedToLoad;

        AdRequest adRequest = new AdRequest.Builder().Build();
        this.interstitialAd.LoadAd(adRequest);
    }
    private void OnDestroy()
    {
        this.interstitialAd.OnAdClosed -= HandleOnAdClosed;
        this.interstitialAd.OnAdFailedToLoad -= HandleOnAdFailedToLoad;
        this.interstitialAd.Destroy();
    }
    public void SetFadeTrigger(string trigger)
    {
        _fadeTrigger = trigger;
    }

    // Изменения: Добавлен метод ShowAdPercent повешен на кнопку реплея
    public void ShowAd()
    {
        if (this.interstitialAd.IsLoaded())
        {
            this.interstitialAd.Show();
        }
        else
        {
            _fadeAnimator.SetTrigger(_fadeTrigger);
        }
    }
    public void ShowAdPercent()
    {
        int percent = 65;
        int range = UnityEngine.Random.Range(0, 101);

        if (this.interstitialAd.IsLoaded() && percent >= range)
        {
            this.interstitialAd.Show();
        }
        else
        {
            _fadeAnimator.SetTrigger(_fadeTrigger);
        }
    }
    public void HandleOnAdClosed(object sender, EventArgs args)
    {
        _fadeAnimator.SetTrigger(_fadeTrigger);
        MonoBehaviour.print("HandleAdClosed event received");
    }
    public void HandleOnAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        _fadeAnimator.SetTrigger(_fadeTrigger);
    }

}