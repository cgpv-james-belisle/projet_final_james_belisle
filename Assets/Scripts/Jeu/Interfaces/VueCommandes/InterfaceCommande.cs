using System;
using UnityEngine;
using UnityEngine.UIElements;

public class InterfaceCommande : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI texteResultat;

    public static Action fermerUI;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SectionRepas.achat += AcheterPlat;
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
        Debug.Log("AcheterPlat appelé");
        //Si c'est le bon plat, on informe le joueur et laisse le contrôleur de file gérer le comportement du client
        if (plat.GetPlat() == FileAttente.Instance.GetPremierClientCommande().GetPlatChoisi())
        {
            FileAttente.Instance.ClientCommandeFaite(true);
            texteResultat.color = Color.forestGreen;
            texteResultat.text = "Satisfait";
        } else
        {
            FileAttente.Instance.ClientCommandeFaite(false);
            texteResultat.color = Color.red;
            texteResultat.text = "Échec";
        }
        ControleurJeu.Instance.ReinitialiserPieces();
    }

    private void OnDisable()
    {
        fermerUI?.Invoke();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
