using System;
using UnityEngine;

public class InterfaceJeu : MonoBehaviour
{
    [SerializeField]
    private GameObject interfaceFinJeu;

    [SerializeField]
    private GameObject interfaceCommande;

    //Événement pour que le contrôleur du joueur déverouille la souris
    public static Action ouvertureUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interfaceFinJeu.SetActive(false);
        GestionScore.partiePerdue += FinirJeu;
    }
    private void FinirJeu()
    {
        //Pauser le jeu
        Time.timeScale = 0.0f;
        interfaceFinJeu.SetActive(true);
        ControleurJoueur.Instance.DeverouillerSouris();
    }

    public void AfficherCommande()
    {
        if (!interfaceCommande.activeSelf)
        {
            interfaceCommande.SetActive(true);
            ouvertureUI?.Invoke();
        }
    }

    private void AfficherReception()
    {
        ouvertureUI?.Invoke();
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
