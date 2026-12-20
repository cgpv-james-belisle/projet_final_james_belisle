using System;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Classe gérant une section de repas dans la scrollview de l'interface de commande
/// </summary>
public class SectionRepas : MonoBehaviour
{
    [SerializeField]
    private Plat repasSection;

    [SerializeField]
    private Nourriture repasGameObject;

    private InterfaceCommande interfaceCommande;

    private Button boutonOr;
    private Button boutonArgent;
    private Button boutonBronze;

    public static event Action<Nourriture> achat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Trouver tous les boutons
        Transform boutons = transform.Find("SectionBoutons");
        boutonOr = boutons.Find("OptionOr").GetComponent<Button>();
        boutonArgent = boutons.Find("OptionArgent").GetComponent<Button>();
        boutonBronze = boutons.Find("OptionBronze").GetComponent<Button>();
        //Afficher le prix du repas
        boutonOr.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = $"{repasSection.prixOr}";
        boutonArgent.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = $"{repasSection.prixArgent}";
        boutonBronze.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = $"{repasSection.prixBronze}";
    }
    /// <summary>
    /// Bouton qui permet d'acheter le plat choisi avec la monnaie "Or"
    /// </summary>
    public void AcheterAvecOr()
    {
        if (ControleurJeu.Instance.NbrOr >= repasSection.prixOr)
        {
            achat?.Invoke(repasGameObject);
        }
    }
    /// <summary>
    /// Bouton qui permet d'acheter le plat choisi avec la monnaie "Argant"
    /// </summary>
    public void AcheterAvecArgent()
    {
        if (ControleurJeu.Instance.NbrArgent >= repasSection.prixArgent)
        {
            achat?.Invoke(repasGameObject);
        }
    }
    /// <summary>
    /// Bouton qui permet d'acheter le plat choisi avec la monnaie "Bronze"
    /// </summary>
    public void AcheterAvecBronze()
    {
        if (ControleurJeu.Instance.NbrBronze >= repasSection.prixBronze)
        {
            achat?.Invoke(repasGameObject);
        }
    }
}
