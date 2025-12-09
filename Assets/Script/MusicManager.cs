using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioSource audioSource;
    public AudioClip backgroundMusic;
    public AudioClip victoryMusic;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        audioSource.loop = true;
        audioSource.clip = backgroundMusic;
        audioSource.Play();
    }

    public void PlayVictoryMusic()
    {
        audioSource.loop = false;
        audioSource.clip = victoryMusic;
        audioSource.Play();
    }
}
