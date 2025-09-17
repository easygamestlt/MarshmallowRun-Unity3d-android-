using UnityEngine;

public class PolarityDeterminant : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoint;

    private SpawnAbility _spawnAbility;

    private void Awake()
    {
        _spawnAbility = FindObjectOfType<SpawnAbility>();
    }
    private void Start()
    {
        _spawnAbility.Spawn(_spawnAbility.abilities[Random.Range(0, _spawnAbility.abilities.Length)], _spawnAbility.score, _spawnPoint, transform);
    }
}
