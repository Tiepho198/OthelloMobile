using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    public AudioClip placeSoundBlack;
    public AudioClip placeSoundWhite;

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayPlace(Player player)
    {
        AudioClip clip = player == Player.Black ? placeSoundBlack : placeSoundWhite;
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}
