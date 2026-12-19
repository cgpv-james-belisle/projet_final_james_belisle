using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FileAttente : MonoBehaviour
{
    [SerializeField]
    private GameObject[] positionsFileCommande;
    [SerializeField]
    private GameObject[] positionsFileReception;

    [field:SerializeField, Tooltip("GameObject qui réfère à la position devant la porte d'entrée")]
    public GameObject PositionEntree { get; private set; }
    private Client[] clientsFileCommande;
    private Client[] clientsFileReception;

    public static FileAttente Instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        //Assigner la longueur de la file de client comme étant égale à la file de positions
        clientsFileCommande = new Client[positionsFileCommande.Length];
        clientsFileReception = new Client[positionsFileReception.Length];
    }
    /// <summary>
    /// Méthode lancée lorsqu'un client apparaît. Elle assigne un emplacement sur la file au client.
    /// </summary>
    /// <param name="client">Le client à guider</param>
    public void AjouterClientListe(Client client)
    {
        if (clientsFileCommande == null)
        {
            Debug.Log("Variable de file non initialisée");
        }
        for (int i = 0; i < positionsFileCommande.Length; i++) {
            if (clientsFileCommande[i] == null)
            {
                clientsFileCommande[i] = client;
                client.ChangerDestination(positionsFileCommande[i].transform.position);
                return;
            }
        }

        //TODO: événement pour activer la barre de patience du client
    }
    /// <summary>
    /// Méthode qui se lance dès qu'un client se voit remettre son plat
    /// </summary>
    /// <param name="satisfait">True: le plat correspond à celui voulu par le client. False: Le plat ne correspond pas</param>
    public void ClientReceptionFaite(bool satisfait)
    {
        if (clientsFileReception[0] != null)
        {
            clientsFileReception[0].QuitterRestaurant(satisfait);
            clientsFileReception[0] = null;
            AvancerFileReception();
            return;
        }
        Debug.Log("Script a essayé de faire quitter un client qui n'est pas dans la file(Reception).");
    }
    /// <summary>
    /// Méthode qui permet de faire avancer le client une fois sa commande faite. 
    /// </summary>
    /// <param name="satisfait">Si true, le client va à la réception (bon plat choisi) Si false, le client quitte le restaurant (mauvais plat choisi)</param>
    public void ClientCommandeFaite(bool satisfait)
    {
        if (clientsFileCommande[0] != null && clientsFileReception.Last() == null)
        {
            if (satisfait)
            {
                //On garde en stock le client qui sera transféré
                Client clientTransfert = clientsFileCommande[0];
                //On le déplace vers la dernière place de la réception
                for (int i = 0; i < clientsFileReception.Length; i++)
                {
                    //Si la place n'est pas prise (on commence par la première, puis on finit avec la dernière
                    if (clientsFileReception[i] == null)
                    {
                        //On transfère le client et on le déplace
                        clientsFileReception[i] = clientTransfert;
                        clientTransfert.ChangerDestination(positionsFileReception[i].transform.position);
                        clientTransfert = null;
                        clientsFileCommande[0] = null;
                        //On brise la boucle
                        i = clientsFileReception.Length;
                    }
                }
                AvancerFileCommande();
                return;
            }
            else
            {
                Debug.Log("commandefaitefalse");
                clientsFileCommande[0].QuitterRestaurant(false);
                ControleurJeu.Instance.ClientPerdu(clientsFileCommande[0].PatienceActuelle);
                clientsFileCommande[0] = null;
                
                AvancerFileCommande();
                return;
            }
        }
            Debug.Log("Script a essayé de faire quitter un client qui n'est pas dans la file(Reception).");
    }
    /// <summary>
    /// Méthode qui permet à tous les clients dans la file de commande d'avancer.
    /// À noter que la méthode a été codée pour une file où aucun client ne quitte abruptement (ne gère pas les emplacements vide entre clients)
    /// </summary>
    public void AvancerFileCommande()
    {
        Debug.Log("Avancement dans file de commande");
        Client clientTransfert;
        if (clientsFileCommande[0] == null)
        {
            //On commence par la deuxième case puisque la première est vide
            for (int i = 1; i < positionsFileCommande.Length; i++)
            {
                //Éviter les erreurs
                if (clientsFileCommande[i] != null)
                {
                    clientTransfert = clientsFileCommande[i];
                    clientsFileCommande[i - 1] = clientTransfert;
                    clientTransfert.ChangerDestination(positionsFileCommande[i-1].transform.position);
                    clientsFileCommande[i] = null;
                    clientTransfert = null;
                }
            }
        }
        else
        {
            Debug.Log("[COMMANDE] File pleine, ne peut avancer.");
        }
    }
    /// <summary>
    /// Méthode qui permet aux clients dans la file de réception d'avancer une fois la place libérée
    /// </summary>
    public void AvancerFileReception()
    {
        Client clientTransfert;

        if (clientsFileReception[0] != null)
        {
            Debug.Log("[RECEPTION] File pleine, ne peut avancer.");
            return;
        }
        //On s'assure aussi de commencer par la seconde case
        for (int i=1;i<clientsFileReception.Length;i++)
        {
            if (clientsFileReception[i] != null)
            {
                clientTransfert = clientsFileReception[i];
                clientsFileReception[i - 1] = clientTransfert;
                clientsFileReception[i] = null;
                clientTransfert.ChangerDestination(positionsFileReception[i-1].transform.position);
                clientTransfert = null;
            }
        }
    }
    /// <summary>
    /// Méthode qui donne la référence du client au début de la file de commande
    /// </summary>
    /// <returns>Le script Client du client à la position de commande</returns>
    public Client GetPremierClientCommande()
    {
        return clientsFileCommande.First();
    }
    /// <summary>
    /// Méthode qui donne la référence du client au début de la file de réception
    /// </summary>
    /// <returns>Le script Client du client à la position de réception</returns>
    public Client GetPremierClientReception()
    {
        return clientsFileReception.First();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
