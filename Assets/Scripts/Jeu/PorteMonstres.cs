using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator), typeof(AudioSource))]
public class PorteMonstres : MonoBehaviour
{
    //Parties du script provenant de la porte de départ
    [SerializeField]
    private GameObject porte;

    [SerializeField]
    private GameObject positionEntrer;

    //Source pour l'utilisation de Dictionnary: https://www.techinterviewnotes.com/courses/csharp-beginner-small-steps-first-app/dictionary-keys-and-safe-lookups
    // https://www.geeksforgeeks.org/c-sharp/dictionary-in-c-sharp/
    private Dictionary<Client, Vector3> clientsDestinations;

    [SerializeField]
    private AudioClip audioFermeture;
    [SerializeField]
    private AudioClip audioOuverture;

    private Animator animator;

    private AudioSource audioSource;
    private NavMeshObstacle porteObstacle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Initialiser le dictionnaire
        clientsDestinations = new Dictionary<Client, Vector3>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        porteObstacle = GetComponentInChildren<NavMeshObstacle>();
    }
    private bool ClientsDansPorte()
    {
        if (clientsDestinations.Count == 0) {
            return false;
        }
        return true;
    }

    private void ClientSorti(Client client)
    {
        //Le dictionnary vérifie déjà si la clé est dans le dictionnaire avant de la supprimer
        clientsDestinations.Remove(client);
    }
    private void ClientEntre(Client client)
    {
        if (!clientsDestinations.ContainsKey(client)) {
            clientsDestinations.Add(client, client.GetDestination());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Client>(out Client client))
        {
            if (!clientsDestinations.ContainsKey(client))
            {
                if (!ClientsDansPorte())
                {
                    //Ceci m'a aidé à résoudre le problème de cheminement de l'agent! https://docs.unity3d.com/6000.1/Documentation/ScriptReference/AI.NavMeshObstacle.html
                    porteObstacle.enabled = false;
                    animator.SetBool("Ouverte", true);
                    audioSource.clip = audioOuverture;
                    audioSource.Play();
                }
                ClientEntre(client);
                
                client.ChangerDestination(positionEntrer.transform.position);
            }
            
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Client>(out Client client))
        {
            if (clientsDestinations.ContainsKey(client))
            {
                if (clientsDestinations.TryGetValue(client, out Vector3 destination))
                {
                    client.ChangerDestination(destination);
                }
                else
                {
                    Debug.Log("Erreur dans la recherche de la destination du client dans le registre");
                    client.ChangerDestination(Vector3.zero);
                }
                ClientSorti(client);
                if (!ClientsDansPorte())
                {
                    porteObstacle.enabled = true;
                    //Puisque le chemin prend pas compte des murs, il faut forcer l'agent à aller directement sous le seuil
                    //client.ChangerDestination(positionEntrer.transform.position);
                    animator.SetBool("Ouverte", false);
                    audioSource.clip = audioFermeture;
                    audioSource.Play();
                    //Après ça, il peut retourner à sa file
                    //client.ChangerDestination(positionDansFile);
                }
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
