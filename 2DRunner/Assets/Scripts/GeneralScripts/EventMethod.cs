using UnityEngine;
using UnityEngine.SceneManagement;

public class EventMethod : MonoBehaviour
{
    private AudioSource _sound;

    private void Start()
    {
        _sound = GetComponent<AudioSource>();
    }
    public void DisableObj()
    {
        gameObject.SetActive(false);
    }

    public void SoundOn()
    {
        _sound.pitch = Random.Range(0.9f, 1.4f);
        _sound.Play();
    }

    public void LoadGame(int indexScene)
    {
        SceneManager.LoadScene(indexScene);
    }

    public void StopTime()
    {
        Time.timeScale = 0.0f;
    }

    public void PlayTime()
    {
        Time.timeScale = 1.0f;
    }
}
