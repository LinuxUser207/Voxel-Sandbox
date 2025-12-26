using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    private AudioSource src;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        src = gameObject.AddComponent<AudioSource>();
    }

    public void PlayOneShot(AudioClip clip, float vol = 1f)
    {
        if (clip == null) return;
        src.PlayOneShot(clip, vol);
    }
}
