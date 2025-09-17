using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LosePlayer : MonoBehaviour
{
    /*  
        Скрипт отвечает за процессы в момент проигрыша игрока, если он попадет на триггер    
     */
    [SerializeField] private MobAdsRewarded _mobAdRewarded;

    [SerializeField] private AudioSource _sound;

    [SerializeField] private GameObject LosePanel;      //UI панель проигрыша
    [SerializeField] private LevelSystem _levelSystem;
    [SerializeField] private ParticleSystem psDeath;         // система частиц, которая должна запуститься в момент проигрыша


    [SerializeField] private Button _extraLifeButton;
    [SerializeField] private Button _extraLifeIcon;

    private AbilityScript abilityScript;                // подключаем скрипт со способностями
    private ScoreCounter _scoreCounter;
    private Animator _animatorBody;         // запуск анимации проигрыша
    private void Start()
    {
        abilityScript = GetComponent<AbilityScript>();
        _scoreCounter = GetComponent<ScoreCounter>();
        _animatorBody = GetComponentInChildren<Animator>();
    }

    private void OnDisable()
    {
        _scoreCounter.SetLoseData();
        _levelSystem.SaveDataLevel();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == GameTags.obstacleTag && !abilityScript.isDisableLose && !abilityScript.isUltra)     
        {     
            StartCoroutine(Lose());     //если триггер это препятсвие, то запускаем корутину проигрыш
        }
    }
    public IEnumerator Lose()                          //корутина
    {
        _sound.Play();
        _animatorBody.SetTrigger("Death");                   //запускаем два аниматора
        psDeath.Play();                                      //запускаем сис. частиц
        Time.timeScale = 0.0f;                          //останавливаем время
        _scoreCounter.SetNewBestScore(); // строчка была выше, проверка бага
        yield return new WaitForSecondsRealtime(0.8f);  //время действия корутины
        LosePanel.SetActive(true);   
    }


    public void StartExtraLife()
    {
        Time.timeScale = 1.0f;
        _animatorBody.SetTrigger("ExtraLife");
        abilityScript.ExtraLifeShield();
        _extraLifeButton.interactable = false;
        _extraLifeIcon.interactable = false;
        LosePanel.SetActive(false);
    }
}
