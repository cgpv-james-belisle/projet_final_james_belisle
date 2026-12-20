using System;
using UnityEngine;
/// <summary>
/// Classe contrôlant l'apparition des interfaces dans le jeu.
/// </summary>
public class InterfaceJeu : MonoBehaviour
{
    #region Interfaces liées
    [SerializeField]
    private GameObject interfaceFinJeu;

    [SerializeField]
    private GameObject interfaceCommande;

    [SerializeField]
    private GameObject interfaceReception;
    [SerializeField]
    private GameObject interfaceOptions;
    #endregion

    [SerializeField]
    private TMPro.TextMeshProUGUI texteNbrClients;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interfaceFinJeu.SetActive(false);
        interfaceOptions.SetActive(false);
        interfaceCommande.SetActive(false);
        
    }

    public void MettreAJourNbrClients(int nbrClients)
    {
        texteNbrClients.text = $"Clients: {ControleurJeu.Instance.NbrClients}";
    }
    /// <summary>
    /// Méthode qui fait s'assicher les commandes (accessible)
    /// </summary>
    public void AfficherCommande()
    {
        if (!interfaceCommande.activeSelf)
        {
            interfaceCommande.SetActive(true);
        }
    }
    /// <summary>
    /// Méthode qui fait se cacher les commandes (accessible)
    /// </summary>
    public void CacherCommande()
    {
        if (interfaceCommande.activeSelf)
        {
            interfaceCommande.SetActive(false);
        }
    }
    /// <summary>
    /// Méthode qui cache toutes les interfaces qui ne sont pas le menu options
    /// </summary>
    public void CacherTousInterfaces()
    {
        interfaceCommande.SetActive(false);
        interfaceReception.SetActive(false);
    }
}