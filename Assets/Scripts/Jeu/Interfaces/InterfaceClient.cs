using TMPro;
using UnityEngine;

/// <summary>
/// Classe gérant l'apparence de l'interface apparaîssant au-dessus des clients
/// </summary>
public class InterfaceClient : MonoBehaviour
{
    [SerializeField]
    private GameObject bulleDialogue;
    [SerializeField, Tooltip("Le textmesh pro du dialogue")] 
    private TextMeshProUGUI texteDialogue;
    [SerializeField]
    private BarrePatience barrePatience;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barrePatience.gameObject.SetActive(false);
        bulleDialogue.gameObject.SetActive(false);
    }
    /// <summary>
    /// Méthode qui permet de modifier la valeur de remplissage de la barre de patience du client
    /// </summary>
    /// <param name="valeurNouvelle"></param>
    public void MettreAJourBarre(int valeurNouvelle)
    {
        barrePatience.MettreAJourPatience(valeurNouvelle);
    }
    /// <summary>
    /// Méthode qui fait apparaître la barre de patience au-dessus du client
    /// </summary>
    /// <param name="patienceMax">Valeur maximale de la barre</param>
    public void ActiverPatience(float patienceMax)
    {
        //Le script Client s'occupera de mettre à jour la barre de patience.
        barrePatience.gameObject.SetActive(true);
    }
    /// <summary>
    /// Méthode qui cache la barre de patience du client
    /// </summary>
    public void DesactiverPatience()
    {
        barrePatience.gameObject.SetActive(false);
    }
    /// <summary>
    /// Méthode qui affiche la boîte de dialogue au-dessus du client
    /// </summary>
    /// <param name="texte">Le texte à afficher dans le dialogue</param>
    public void AfficherDialogue(string texte)
    {
        bulleDialogue.SetActive(true);
        texteDialogue.text = texte;
    }
    /// <summary>
    /// Méthode qui cache la boîte de dialogue au-dessus du client
    /// </summary>
    public void CacherDialogue()
    {
        bulleDialogue.SetActive(false);
    }
}
