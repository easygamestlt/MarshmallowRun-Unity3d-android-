using System.Collections;
using UnityEngine;

public class SpawnAbility : MonoBehaviour
{
    public GameObject[] abilities;
    public GameObject score;

    private bool _isShance;
    private int _percent;

    private Coroutine _timeRoutine;

    private void Start()
    {
        Move();
    }
    public void Spawn(GameObject obj1, GameObject obj2, Transform spawnPoint, Transform parent)
    {
        GameObject child;
        if (_isShance)
        {
            child = Instantiate(obj1, spawnPoint.position, Quaternion.identity);
            child.transform.SetParent(parent);
            _isShance = false;
        }
        else if (!_isShance)
        {
            child = Instantiate(obj2, spawnPoint.position, Quaternion.identity);
            child.transform.SetParent(parent);
        }
    }

    private void ShanceSpawn()
    {
        int range = Random.Range(0, 101);

        _percent += 25;
        if (_percent >= range)
        {
            _percent = 0;
            _isShance = true;
        }
    }
    public IEnumerator TimeSpawn()
    {
        while(!_isShance)
        {
            yield return new WaitForSecondsRealtime(10);
            ShanceSpawn();
            yield return null;
        }

        _timeRoutine = null;
    }

    public void Move()
    {
        _timeRoutine = StartCoroutine(TimeSpawn());
    }

    public void Stop()
    {
        if (_timeRoutine != null)
        {
            StopCoroutine(_timeRoutine);
            _timeRoutine = null;
        }
    }
}
