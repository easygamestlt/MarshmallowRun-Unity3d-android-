using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;

public class MobAdsRewarded : MonoBehaviour
{
    [SerializeField] private LosePlayer _losePlayer;

    private RewardedAd rewardedAd;
    private bool _extraLife = false;
    public bool ExtraLife => _extraLife;

#if UNITY_ANDROID
    private const string rewardedUnitId = "ca-app-pub-4919862856430981/1697963275"; //реальный айди
#elif UNITY_IPHONE
    private const string rewardedUnitId = "";
#else
    private const string rewardedUnitId = "unexpected_platform";
#endif
    private void OnEnable()
    {
        this.rewardedAd = new RewardedAd(rewardedUnitId);

        this.rewardedAd.OnUserEarnedReward += HandleUserEarnedReward;
        this.rewardedAd.OnAdClosed += HandleRewardedAdClosed;

        AdRequest adRequest = new AdRequest.Builder().Build();
        this.rewardedAd.LoadAd(adRequest);
    }
    private void OnDestroy()
    {
        this.rewardedAd.OnUserEarnedReward -= HandleUserEarnedReward;
        this.rewardedAd.OnAdClosed -= HandleRewardedAdClosed;
        this.rewardedAd.Destroy();
    }
    public void ShowRewardedAd()
    {
        if (this.rewardedAd.IsLoaded())
        {
            this.rewardedAd.Show(); 
        }
    }
    public void HandleUserEarnedReward(object sender, Reward args)
    {
        string type = args.Type;
        _extraLife = true;
        _losePlayer.StartExtraLife();
        MonoBehaviour.print(
            "HandleRewardedAdRewarded event received for "
                        + _extraLife.ToString() + " " + type);

    }
    public void HandleRewardedAdClosed(object sender, EventArgs args)
    {
        _extraLife = false;
        MonoBehaviour.print("HandleRewardedAdClosed event received");
    }


}