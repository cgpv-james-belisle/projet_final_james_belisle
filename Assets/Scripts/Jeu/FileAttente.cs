using System;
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
                Debug.Log($"Destination choisie pour le {client.name}: {positionsFileCommande[i].gameObject.name}");
                return;
            }
        }

        //TODO: événement pour activer la barre de patience du client
    }
    public void ClientSatisfaitReception(bool satisfait)
    {
        if (clientsFileReception[0] != null)
        {
            clientsFileReception[0].QuitterRestaurant(satisfait);
            ControleurJeu.Instance.ClientServi(satisfait ?
                clientsFileReception[0].PatienceActuelle :
                -clientsFileReception[0].PatienceActuelle);
            clientsFileReception[0] = null;
            AvancerFile();
            return;
        }
        Debug.Log("Script a essayé de faire quitter un client qui n'est pas dans la file(Reception).");
    }

    public void ClientSatisfaitCommande()
    {
        if (clientsFileCommande[0] != null && clientsFileReception.Last() == null)
        {
            //On garde en stock le client qui sera transféré
            Client clientTransfert = clientsFileCommande[0];
            //On le déplace vers la dernière place de la réception
            for (int i=0;i<clientsFileReception.Length;i++)
            {
                //Si la place n'est pas prise (on commence par la première, puis on finit avec la dernière
                if (clientsFileReception[i] == null)
                {
                    //On transfère le client et on le déplace
                    clientsFileReception[i] = clientTransfert;
                    clientTransfert.ChangerDestination(positionsFileReception[i].transform.position);
                    clientTransfert = null;
                    clientsFileCommande[0] = null;
                    //On brise la bouche
                    i = clientsFileReception.Length;
                }
            }
            AvancerFile();
            return;
        }
        Debug.Log("Script a essayé de faire quitter un client qui n'est pas dans la file(Reception).");
    }
    private void AvancerFileCommande()
    {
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
                    clientTransfert.ChangerDestination(positionsFileCommande[i--].transform.position);
                    clientTransfert = null;
                }
            }
        }
        else
        {
            Debug.Log("[COMMANDE] File pleine, ne peut avancer.");
        }
    }
    private void AvancerFileReception()
    {
        Client clientTransfert;
        if (clientsFileReception[0] == null)
        {
            //On s'assure aussi de commencer par la seconde case
            for (int i=1;i<clientsFileReception.Length;i++)
            {
                if (clientsFileReception[i] == null)
                {
                    clientTransfert = clientsFileReception[i];
                    clientsFileReception[i - 1] = clientTransfert;
                    clientTransfert.ChangerDestination(positionsFileReception[i--].transform.position);
                    clientTransfert = null;
                }
            }
        } else
        {
            Debug.Log("[RECEPTION] File pleine, ne peut avancer.");
        }
    }
    private void AvancerFile()
    {
        //Doit être utilisé après ClientSatisfait();
        Client clientTransfert ;
        //On fait -2 puisque la première case de la file est déjà traitée
        for (int i = 1; i < positionsFileReception.Length - 2; i++) {
            //Éviter les erreurs et lels traitements si la file ne contient rien.
            if (clientsFileReception[i] != null)
            {
                clientTransfert = clientsFileReception[i];
                clientsFileReception[i - 1] = clientTransfert;
                clientTransfert.ChangerDestination(positionsFileReception[i].transform.position);
                clientTransfert = null;
                clientsFileReception[i] = null;
            }
        }
        //On transfère le client
        clientTransfert = clientsFileCommande[0];
        clientsFileCommande[0] = null;
        //S'assurer que la file de commande n'est pas vide avant de la faire avancer aussi
        if (clientsFileCommande[0] != null)
        {
            for (int i = 0; i < positionsFileReception.Length; i++)
            {
                if (clientsFileReception[i] == null)
                {
                    clientsFileReception[i] = clientTransfert;
                    clientTransfert.ChangerDestination(positionsFileCommande[i].transform.position);
                    clientTransfert = null;
                    //On force la boucle à s'arrêter
                    i = positionsFileReception.Length + 1;
                }
            }
            for (int i = 1; i < positionsFileCommande.Length; i++)
            {
                //Éviter les erreurs
                if (clientsFileCommande[i] != null)
                {
                    clientTransfert = clientsFileCommande[i];
                    clientsFileCommande[i - 1] = clientTransfert;
                    clientTransfert = null;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
