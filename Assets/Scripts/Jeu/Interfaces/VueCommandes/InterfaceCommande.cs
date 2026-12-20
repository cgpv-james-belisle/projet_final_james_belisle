using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Classe gérant l'interface de commande dans son fonctionnement et son apparence
/// </summary>
public class InterfaceCommande : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI texteResultat;

    [SerializeField, Tooltip("UI de réception qui se ferme si celui ci est ouvert")]
    private GameObject uiReception;

    [SerializeField, Tooltip("L'objet qui s'occupe de contenir les données de plats achetés en tout temps")]
    private DonneesReception donnees;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SectionRepas.achat += AcheterPlat;
    }

    private void OnEnable()
    {
        uiReception.SetActive(false);
        ControleurJoueur.Instance.DeverouillerSouris();
    }


    private void OnDestroy()
    {
        SectionRepas.achat -= AcheterPlat;
    }
    /// <summary>
    /// Fonction qui se lance lorsque le joueur achète un plat
    /// </summary>
    /// <param name="plat">Le plat acheté</param>
    public void AcheterPlat(Nourriture plat)
    {
        //Si c'est le bon plat, on informe le joueur et laisse le contrôleur de file gérer le comportement du client
        if (plat.GetPlat() == FileAttente.Instance.GetPremierClientCommande().GetPlatChoisi())
        {
            FileAttente.Instance.ClientCommandeFaite(true);
            texteResultat.color = Color.forestGreen;
            texteResultat.text = "Satisfait";
            //Si c'est le bon plat, on le garde en stock pour plus tard
            donnees.AjouterRepas(plat);
        } else
        {
            FileAttente.Instance.ClientCommandeFaite(false);
            texteResultat.color = Color.red;
            texteResultat.text = "Échec";
        }
        ControleurJeu.Instance.ReinitialiserPieces();
        SpawnPieces.Instance.AchatFini();
        
    }

    private void OnDisable()
    {
        ControleurJoueur.Instance.VerouillerSouris();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
