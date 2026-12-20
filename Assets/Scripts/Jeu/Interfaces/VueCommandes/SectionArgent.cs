using UnityEngine;
/// <summary>
/// Classe s'occupant de l'apparence des compteurs d'argent sur l'interface de commande
/// </summary>
public class SectionArgent : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI quantiteOr;
    [SerializeField]
    private TMPro.TextMeshProUGUI quantiteArgent;
    [SerializeField]
    private TMPro.TextMeshProUGUI quantiteBronze;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quantiteArgent.text = $"Argent: {ControleurJeu.Instance.NbrArgent}";
        quantiteBronze.text = $"Bronze: {ControleurJeu.Instance.NbrBronze}";
        quantiteOr.text = $"Or: {ControleurJeu.Instance.NbrOr}";
    }

    public void MiseAJourMontant()
    {
        quantiteArgent.text = $"Argent: {ControleurJeu.Instance.NbrArgent}";
        quantiteBronze.text = $"Bronze: {ControleurJeu.Instance.NbrBronze}";
        quantiteOr.text = $"Or: {ControleurJeu.Instance.NbrOr}";
    }

    // Update is called once per frame
    void Update()
    {

    }
}
