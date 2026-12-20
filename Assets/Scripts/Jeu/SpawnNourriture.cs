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
    /// <summary>
    /// Méthode qui fait apparaître un plat au-dessus du spawner.
    /// </summary>
    /// <param name="plat">Le modèle du plat à faire apparaître</param>
    public void ApparaitrePlat(Nourriture plat)
    {
        audioSource.Play();
        Instantiate(plat, transform.position, Quaternion.identity, transform);
        StartCoroutine(DelaiDespawnNourriture(plat));
    }
    /// <summary>
    /// Méthode qui permet au joueur de voir la nourriture avant que le client la "mange"
    /// </summary>
    /// <param name="platEnlever">Le plat à supprimer</param>
    /// <returns>Attente de 1 seconde</returns>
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
}
