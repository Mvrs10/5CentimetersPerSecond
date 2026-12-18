using UnityEngine;

public enum SoundType
{
    CLICK,
    BGM,
    BGM2,
    WALK,
    JUMP,
    LAND,
    BOUNCE,
    FALL
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundClips;

    private static SoundManager instance;
    private bool soundEnabled = true;

    private AudioSource bgmSource;
    private AudioSource sfxSource;

    public static bool IsSoundEnabled =>
        instance == null || instance.soundEnabled;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log("Destroying duplicate Sound");
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = GetComponent<AudioSource>();
        bgmSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        AudioListener.volume = 1.0f;
    }

    public static void SetSoundEnabled(bool enabled)
    {
        if (instance == null)
        {
            return;
        }

        instance.soundEnabled = enabled;

        AudioListener.volume = enabled ? 1.0f : 0.0f;

        if (!enabled)
        {
            instance.StopAllSounds();
        }
        else
        {
            PlaySound(SoundType.BGM);
        }
    }

    public static void PlaySound(SoundType type, float volume = 1.0f)
    {
        if (instance == null || !instance.soundEnabled)
        {
            return;
        }

        if (type == SoundType.BGM || type == SoundType.BGM2)
        {
            instance.bgmSource.clip = instance.soundClips[(int)type];
            instance.bgmSource.loop = true;
            instance.bgmSource.volume = volume - 0.8f;

            if (!instance.bgmSource.isPlaying)
            {
                instance.bgmSource.Play();
            }
        }
        else
        {
            instance.sfxSource.PlayOneShot(instance.soundClips[(int)type], volume);
        }
    }

    public static void StopBGM()
    {
        if (instance == null || instance.bgmSource == null)
        {
            return;
        }

        instance.bgmSource.Stop();
        instance.bgmSource.clip = null;
    }

    public static void StopSound()
    {
        if (instance == null)
        {
            return;
        }

        instance.StopAllSounds();
    }

    private void StopAllSounds()
    {
        if (bgmSource != null)
        {
            bgmSource.Stop();
            bgmSource.clip = null;
        }

        if (sfxSource != null)
        {
            sfxSource.Stop();
        }
    }
}
