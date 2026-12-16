using System;
using UnityEngine;

public class InterfaceJeu : MonoBehaviour
{
    [SerializeField]
    private GameObject interfaceFinJeu;

    [SerializeField]
    private GameObject interfaceCommande;

    [SerializeField]
    private GameObject interfaceOptions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interfaceFinJeu.SetActive(false);
        interfaceOptions.SetActive(false);
        interfaceCommande.SetActive(false);
        //Pour ajouter sa contribution à la partie perdue
        GestionScore.partiePerdue += FinirJeu;
    }
    private void FinirJeu()
    {
        //Pauser le jeu
        ControleurJeu.Instance.PauserJeu();
        interfaceFinJeu.SetActive(true);
        ControleurJoueur.Instance.DeverouillerSouris();
    }

    public void AfficherCommande()
    {
        if (!interfaceCommande.activeSelf)
        {
            interfaceCommande.SetActive(true);
        }
    }
    public void CacherCommande()
    {
        if (interfaceCommande.activeSelf)
        {
            interfaceCommande.SetActive(false);
        }
    }

    public void AfficherOptions()
    {
        interfaceOptions.SetActive(true);
    }

    private void OnDestroy()
    {
        GestionScore.partiePerdue -= FinirJeu;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
