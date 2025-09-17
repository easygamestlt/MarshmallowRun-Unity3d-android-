using System.Collections;
using UnityEngine;

public class DestroyScoreObject : MonoBehaviour
{
    /*
     
        Уничтожение объекта монетки, при уничтожении спавниться система частиц и сразу срабатывает при появлении 
     
     */
    [SerializeField] private GameObject _coinBody;

    private AudioController _audioController;
    private AudioSource _sound;
    private ParticleSystem _ps_score;

    private void Start()
    {
        _audioController = FindObjectOfType<AudioController>();
        _sound = GetComponent<AudioSource>();
        _ps_score = GetComponent<ParticleSystem>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(GameTags.playerTag))
        {
            if (_audioController.isSound == 0)
                _sound.mute = true;
            StartCoroutine(DestroyCoin());
        }
    }
    
    public IEnumerator DestroyCoin()
    {
        _sound.pitch = Random.Range(1.0f,1.07f);
        _sound.Play();
        _ps_score.Play();
        _coinBody.SetActive(false);
        yield return new WaitForSeconds(1.3f);
        Destroy(gameObject);
        yield return null;
    }
}
