using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SpawnObjects : MonoBehaviour
{
    [SerializeField] private LocationData _location;
    /*[SerializeField] private GameObject[] abilityPrefab;*/

    private LocationData.TypePrefab _type;
    private GameObject[] _selectedPrefab;
    private Vector3 _spawnPointObstacle;
    private Vector3 _spawnPointCoin;
    [SerializeField] private GameObject _lineObject;
    private GameObject _coinPrefab;
    private int _index;

    private readonly float _posY = 12.0f;

    private float _distanceY;
    private void Start()
    {
        InitializePrefabs();
        Clear();
    }
    public void Spawn(GameObject spawnObj, Vector2 spawnPos)
    {
        spawnObj = Instantiate(spawnObj, spawnPos, spawnObj.transform.rotation);
    }
    public void InitializePrefabs()
    {
        (_selectedPrefab, _type) = _location.GetRandomPrefabArray();
        (_spawnPointObstacle, _spawnPointCoin) = _location.InitializeObstacle(_type);
        _spawnPointObstacle.y = _posY;
        _index = Random.Range(0, _selectedPrefab.Length);
        Spawn(_lineObject, _lineObject.transform.position);
        if (_type == _location.GetObstaclePrefabType())
        {
            Spawn(_location.coinPrefab, _spawnPointCoin);
            _coinPrefab.transform.SetParent(_lineObject.transform);
        }
        Spawn(_selectedPrefab[_index], _spawnPointObstacle);
        _selectedPrefab[_index].transform.SetParent(_lineObject.transform);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(GameTags.spawnerTag))
        {
            InitializePrefabs();
            Clear();
        }
    }

    private void Clear()
    {
        _lineObject = null;
        _coinPrefab = null;
        _selectedPrefab = null;
    }
}