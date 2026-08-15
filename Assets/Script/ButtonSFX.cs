using UnityEngine;

public class ButtonSFX : MonoBehaviour
{
    public AudioSource audioSource;

    public void PlayClickSound()
    {
        audioSource.PlayOneShot(audioSource.clip);
    }
}