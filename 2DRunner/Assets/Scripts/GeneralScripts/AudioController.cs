using UnityEngine;

public class AudioController: MonoBehaviour
{
    [SerializeField] private AudioSource[] allSound;
    [SerializeField] private AudioSource[] allMusic;

    [SerializeField] private GameObject buttOnSound;
    [SerializeField] private GameObject buttOffSound;
    [SerializeField] private GameObject buttOnMusic;
    [SerializeField] private GameObject buttOffMusic;

    public float isSound;
    public float isMusic;

    private void Start()
    {
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keySound))
            isSound = PlayerPrefs.GetFloat(PlayerPrefsKeys.keySound);
        if (PlayerPrefs.HasKey(PlayerPrefsKeys.keyMusic))
            isMusic = PlayerPrefs.GetFloat(PlayerPrefsKeys.keyMusic);

        if (isSound == 0)
        {
            buttOffSound.SetActive(true);
            buttOnSound.SetActive(false);
            for (int i = 0; i < allSound.Length; i++)
            {
                allSound[i].mute = true;
            }
        }

        if (isMusic == 0)
        {
            buttOffMusic.SetActive(true);
            buttOnMusic.SetActive(false);
            for (int i = 0; i < allMusic.Length; i++)
            {
                allMusic[i].mute = true;
            }
        }
    }
    public void SoundOn()
    {
        for (int i = 0; i < allSound.Length; i++)
        {
            allSound[i].mute = false;
        }
        isSound = 1;
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keySound, isSound);
    }
    public void SoundOff()
    {
        for (int i = 0; i < allSound.Length; i++)
        {
            allSound[i].mute = true;
        }
        isSound = 0;
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keySound, isSound);
    }

    public void MusicOn()
    {
        for (int i = 0; i < allMusic.Length; i++)
        {
            allMusic[i].mute = false;
        }
        isMusic = 1;
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMusic, isMusic);
    }
    public void MusicOff()
    {
        for (int i = 0; i < allMusic.Length; i++)
        {
            allMusic[i].mute = true;
        }
        isMusic = 0;
        PlayerPrefs.SetFloat(PlayerPrefsKeys.keyMusic, isMusic);
    }
}