using UnityEngine;

public class Musicstop : MonoBehaviour
{
    public AudioClip firstSong;
    public AudioClip secondSong;
    public AudioClip thirdSong;
    public AudioSource audioSource;

    private int currentSongIndex;

    void Start()
    {
        audioSource.loop = true;
        PlaySong(firstSong);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || currentSongIndex >= 2)
        {
            return;
        }

        currentSongIndex++;

        if (currentSongIndex == 1)
        {
            PlaySong(secondSong);
        }
        else
        {
            PlaySong(thirdSong);
        }
    }

    private void PlaySong(AudioClip song)
    {
        if (song == null)
        {
            return;
        }

        audioSource.Stop();
        audioSource.clip = song;
        audioSource.Play();
    }
}
