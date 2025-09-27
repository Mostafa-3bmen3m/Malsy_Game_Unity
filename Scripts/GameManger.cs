using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManger : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource soundSource;
    public AudioClip soundEffect;
    public float volume = 0.7f;
    
    void Start()
    {
        if (soundSource != null && soundEffect != null)
        {
            soundSource.clip = soundEffect;
            soundSource.volume = volume;
            soundSource.Play();
        }
    }

    void Update()
    {
        
    }
    
    public void StopSound()
    {
        if (soundSource != null && soundSource.isPlaying)
        {
            soundSource.Stop();
        }
    }
}
