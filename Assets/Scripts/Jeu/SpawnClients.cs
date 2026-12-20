using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Classe gérant la vitesse d'apparition de clients ainsi que leur comportement de départ
/// </summary>
public class SpawnClients : MonoBehaviour
{
    [SerializeField]
    private Client[] prefabClients;

    [field:SerializeField] //Valeur de base de 5.0f
    public float DelaiSpawn {get;private set;} 

    private int nbrClients;

    private int clientsServis;
    /// <summary>
    /// Liste contenant les scriptable objects des plats
    /// </summary>
    private Plat[] plats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Client.onClientParti += ClientParti;
        nbrClients = 3 + PlayerPrefs.GetInt("Difficulte");
        ControleurJeu.Instance.SetNbrClients(nbrClients);
        clientsServis = 0;
        //Apparement j'ai pas besoin de mettre un nom de dossier dans l'appel puisqu'il me retourne juste ceux de type Plat.
        plats = Resources.LoadAll<Plat>("/");
        if (plats == null || plats.Length == 0)
        {
            Debug.Log("Ressources de scriptable object non trouvées pour les plats");
        }
        StartCoroutine(CoroutineSpawnCients());
    }

    private void ApparaitreClient(Client client)
    {
        //Source pour trouver la surface navmesh la plus proche: https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/ai/navmesh/sampleposition
        if (NavMesh.SamplePosition(
        transform.position,
        out NavMeshHit emplacementNavMesh,
        5f, //Distance maximale 
        NavMesh.AllAreas)) //Pour vraiment couvrir toute les surfaces (il vise la plus proche, donc le tapis.
        {//Forcer le client à spawn sur un navmesh afin d'éviter les bugs.
            Client clientChoisi = Instantiate(client, emplacementNavMesh.position, Quaternion.identity, transform);
            clientChoisi.ChoisirCommande(ChoixRepas());
            StartCoroutine(CoroutineDelaiDestination(clientChoisi));
            
        } else
        {
            //Si aucun navmesh, alors malheureusement on spawne pas
            Debug.Log("Aucune surface navmesh trouvée près du spawn à clients.");
        }
    }
    private IEnumerator CoroutineDelaiDestination(Client clientChoisi)
    {
        yield return new WaitForSeconds(1.0f);
        ControleurJeu.Instance.AssignerFile(clientChoisi);
    }
    /// <summary>
    /// Choisis au hasard le plat du client
    /// </summary>
    /// <returns>Le type de plat assigné à la commande du client</returns>
    private Plat ChoixRepas()
    {
        Plat platChoisi = plats[Random.Range(0, plats.Length)];
        return platChoisi;
    }
    /// <summary>
    /// Méthode qui se lance lorsqu'un client disparaît.
    /// Permet de faire progresser la partie
    /// </summary>
    private void ClientParti()
    {
        clientsServis++;
        ControleurJeu.Instance.SetNbrClients(nbrClients- clientsServis);
        if (clientsServis == nbrClients)
        {
            ControleurJeu.Instance.PartieFinie(true);
        }
    }
    /// <summary>
    /// Coroutine gérant le délai entre chaque apparition de client
    /// </summary>
    /// <returns>Attente de 5 secondes soustrait par l'index de difficulte (0-2)/returns>
    private IEnumerator CoroutineSpawnCients()
    {
        //Script fortement inspiré de la page 157 de ce document: https://connect-prd-cdn.unity.com/20190813/b14a9067-6cd7-4789-876f-0f4ea0d3507e/All%20Lesson%20Plans.pdf?utm_source=chatgpt.com#page=157
        for (int i=0;i<nbrClients;i++)
        {
            //Les difficultes vont de 0 à 2, donc c'est correct
            yield return new WaitForSeconds(5 - PlayerPrefs.GetInt("Difficulte"));
            //Diversifier les clients en laissant au hasard leur chances d'apparition
            int idClient = Random.Range(0, prefabClients.Length);
            ApparaitreClient(prefabClients[idClient]);
        }
    }

    private void OnDestroy()
    {
        //Se désabonner pour la sécurité
        Client.onClientParti -= ClientParti;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
