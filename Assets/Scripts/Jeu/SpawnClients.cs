using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;

public class SpawnClients : MonoBehaviour
{
    [SerializeField]
    private Client[] prefabClients;

    private float rechargeSpawn;
    private bool peutSpawn;

    private int nbrClients;
    /// <summary>
    /// Liste contenant les scriptable objects des plats
    /// </summary>
    private Plat[] plats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        peutSpawn = true;
        //TODO: modifier le temps de recharge avec la difficulté
        rechargeSpawn = 10.5f;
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
        //Aidé par une requête faite à ChatGPT le 19 Novembre 2026 sur un problème concernant le navmesh agent mal assigné lors de l'instanciation.
        Client clientChoisi = Instantiate(client, transform.position, Quaternion.identity);
        clientChoisi.ChoisirCommande(ChoixRepas());
        ControleurJeu.Instance.AssignerFile(clientChoisi);
    }

    private Plat ChoixRepas()
    {
        Plat platChoisi = plats[Random.Range(0, plats.Length)];
        return platChoisi;
    }

    private IEnumerator CoroutineSpawnCients()
    {
        if (peutSpawn == true)
        {
            //Diversifier les clients en laissant au hasard leur chances d'apparition
            int idClient = Random.Range(0, prefabClients.Length);

            ApparaitreClient(prefabClients[idClient]);

            //if listeclient.nbrClients < 3 
            //réduire cooldown de 3 secondes
            peutSpawn = false;
            yield return new WaitForSeconds(3);
            peutSpawn = true;
        }
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
