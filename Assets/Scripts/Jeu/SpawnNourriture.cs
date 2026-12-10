using UnityEngine;

public class SpawnNourriture : MonoBehaviour
{

    private AudioSource audioSource;

    public Nourriture PlatActuel { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void ApparaitrePlat(Nourriture plat)
    {
        audioSource.Play();
        PlatActuel = plat;
        Instantiate(PlatActuel, transform.position, Quaternion.identity, transform);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
