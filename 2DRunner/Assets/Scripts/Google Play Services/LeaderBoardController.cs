using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

public class LeaderBoardController : MonoBehaviour
{
    [SerializeField] private EconomicSystem _economicSystem;

    private const string leaderBoardId = "CgkI7cPj4t0FEAIQAA";

    private void Awake()
    {
        PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder().Build();
        PlayGamesPlatform.InitializeInstance(config);
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
        Social.localUser.Authenticate(success => 
        {
            if (success) 
            {
                ReportData();
            }
            else 
            {
            }
        });        
    }
    private void OnApplicationQuit()
    {
        PlayGamesPlatform.Instance.SignOut();  //ѕосто€нно заставл€ет авторизироватьс€ в игре
    }
    private void ReportData()
    {
        Social.ReportScore((int)_economicSystem.GetBestScore, leaderBoardId, (bool success) => { });
    }
    public void ShowLeaderBoard()
    {
        Social.ShowLeaderboardUI();
    }
}
