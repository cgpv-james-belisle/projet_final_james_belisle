using System.Collections;
using UnityEngine;

public class SpawnNourriture : MonoBehaviour
{

    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void ApparaitrePlat(Nourriture plat)
    {
        audioSource.Play();
        Instantiate(plat, transform.position, Quaternion.identity, transform);
        StartCoroutine(DelaiDespawnNourriture(plat));
    }

    private IEnumerator DelaiDespawnNourriture(Nourriture platEnlever)
    {
        yield return new WaitForSeconds(1);
        FileAttente.Instance.GetPremierClientReception().ReceptionCommande(platEnlever.GetPlat());
        foreach (Transform repas in transform)
        {
            if (repas.GetComponent<Nourriture>() != null)
            {
                Destroy(repas.gameObject);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
