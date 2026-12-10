using UnityEngine;
using UnityEngine.Audio;

[RequireComponent (typeof(AudioSource))]
public class Musique : MonoBehaviour
{
    [SerializeField]
    private float volumeBase = 0.5f;

    private AudioSource sourceAudio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sourceAudio = GetComponent<AudioSource>();
        sourceAudio.volume = volumeBase;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
