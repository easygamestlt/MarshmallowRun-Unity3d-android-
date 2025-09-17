using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/* 
 
    Этот скрипт предназначен для определения видов спсобностей
    Все способности сделаны в корутинах, чтобы сразу задать им определённое время выполнения в секундах

 */
public class AbilityScript : MonoBehaviour
{
    [HideInInspector] public bool isDisableLose;
    [HideInInspector] public bool isMagnet;
    [HideInInspector] public bool isUltra;

    [SerializeField] private AbilityData[] _abilityData;
    [SerializeField] private SceneController _sceneController;
    [SerializeField] private CloudsSpeed _cloudsSpeed;

    [SerializeField] private Slider _abilityBar;
    [SerializeField] private Image _imageAbilityIcon;

    [SerializeField] private AudioSource _soundAbility;

    private ScoreCounter _scoreCounter;
    private SpawnAbility _spawnAbility;

    private float _gainAcceleration = 12.0f;
    private float _time;
    private void Start()
    {
        _scoreCounter = GetComponent<ScoreCounter>();
        _spawnAbility = GetComponent<SpawnAbility>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == GameTags.abilityDoubleCoin)
        {
            DisableAbility();
            SetInitialValues(collision);
            StartCoroutine(doubleCoin());
        }
        else if (collision.tag == GameTags.abilityShield)
        {
            DisableAbility();
            SetInitialValues(collision);
            StartCoroutine(shield());
        }
        else if (collision.tag == GameTags.abilityAcceleration)
        {
            DisableAbility();
            SetInitialValues(collision);
            StartCoroutine(acceleration());
        }
        else if (collision.tag == GameTags.abilityMagnet)
        {
            DisableAbility();
            SetInitialValues(collision);
            StartCoroutine(magnet());
        }
    }

    public void ExtraLifeShield()
    {
        DisableAbility();
        SetInitialValuesShield();
        StartCoroutine(shield());
    }
    private void SetInitialValuesShield()
    {
        _abilityBar.gameObject.SetActive(true);

        for (int i = 0; i < _abilityData.Length; i++)
        {
            if (_abilityData[i].nameAbility == GameTags.abilityShield)
            {
                _imageAbilityIcon.sprite = _abilityData[i].iconBar;
                _time = _abilityData[i].timeAbility;
                _abilityData[i].SpawnParticle(transform);
                _abilityData[i].abilityParticle.gameObject.SetActive(true);
                break;
            }
        }
        _abilityBar.maxValue = _time;
        _abilityBar.value = _abilityBar.maxValue;
    }
    private void SetInitialValues(Collider2D obj)
    {
        _abilityBar.gameObject.SetActive(true);

        for (int i = 0; i < _abilityData.Length; i++)
        {
            if (_abilityData[i].nameAbility == obj.tag)
            {
                _imageAbilityIcon.sprite = _abilityData[i].iconBar;
                _time = _abilityData[i].timeAbility;
                _abilityData[i].SpawnParticle(transform);
                _abilityData[i].abilityParticle.gameObject.SetActive(true);
                break;
            }
        }
        _abilityBar.maxValue = _time;
        _abilityBar.value = _abilityBar.maxValue;
        _soundAbility.Play();
        Destroy(obj.gameObject);
    }
    private void DisableAbility()
    {
        StopAllCoroutines();
        _abilityBar.gameObject.SetActive(false);

        _scoreCounter.gain = 1;
        isMagnet = false;
        isDisableLose = false;
        if (isUltra)
        {
            _sceneController.globalSpeed -= _gainAcceleration;
            _cloudsSpeed.ChangeSpeedCloud(-2.2f);
        }
        isUltra = false;

        for (int i = 0; i < _abilityData.Length; i++)
        {
            _abilityData[i].abilityParticle.gameObject.SetActive(false);
            _abilityData[i].DestroyParticle();
        }
    }
    public IEnumerator acceleration()
    {
        isUltra = true;
        _sceneController.globalSpeed += _gainAcceleration;
        _cloudsSpeed.ChangeSpeedCloud(2.2f);
        while(_time > _abilityBar.minValue)
        {
            _time -= Time.deltaTime;
            _abilityBar.value = _time;
            yield return null;
        }
        DisableAbility();
        _spawnAbility.Move();
    }
    public IEnumerator doubleCoin()
    {
        _scoreCounter.gain = 2;
        while(_time > _abilityBar.minValue)
        {
            _time -= Time.deltaTime;
            _abilityBar.value = _time;
            yield return null;
        }
        DisableAbility();
        _spawnAbility.Move();
    }
    public IEnumerator magnet()
    {
        isMagnet = true;
        while(_time > _abilityBar.minValue)
        {
            _time -= Time.deltaTime;
            _abilityBar.value = _time;
            yield return null;
        }
        DisableAbility();
        _spawnAbility.Move();
    }
    public IEnumerator shield()
    {
        isDisableLose = true;
        while (_time > _abilityBar.minValue)
        {
            _time -= Time.deltaTime;
            _abilityBar.value = _time;
            yield return null;
        }
        DisableAbility();
        _spawnAbility.Move();
    }
}