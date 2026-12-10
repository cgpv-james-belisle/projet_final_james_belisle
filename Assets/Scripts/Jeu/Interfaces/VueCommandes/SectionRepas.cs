using System;
using UnityEngine;
using UnityEngine.UI;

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

    public void AcheterAvecOr()
    {
        if (ControleurJeu.Instance.NbrOr >= repasSection.prixOr)
        {
            achat?.Invoke(repasGameObject);
        }
    }
    public void AcheterAvecArgent()
    {
        if (ControleurJeu.Instance.NbrArgent >= repasSection.prixArgent)
        {
            achat?.Invoke(repasGameObject);
        }
    }
    public void AcheterAvecBronze()
    {
        if (ControleurJeu.Instance.NbrBronze >= repasSection.prixBronze)
        {
            achat?.Invoke(repasGameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
