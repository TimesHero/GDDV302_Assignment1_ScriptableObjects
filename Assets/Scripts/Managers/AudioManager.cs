using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set;}

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        else
        {
            Destroy(gameObject);
        }
    }

    [SerializeField] private AudioSource sfxSource;
    private void OnEnable() 
    {
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();    
    }

    public void PlaySFX(AudioClip sampleSFX)
    {
        if (sampleSFX == null)
        {
            return;
        }

        sfxSource.PlayOneShot(sampleSFX);
    }

}