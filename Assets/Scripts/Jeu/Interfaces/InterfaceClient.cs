using TMPro;
using UnityEngine;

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
    public void MettreAJourBarre(int valeurNouvelle)
    {
        barrePatience.MettreAJourPatience(valeurNouvelle);
    }
    public void ActiverPatience(float patienceMax)
    {
        //Le script Client s'occupera de mettre à jour la barre de patience.
        barrePatience.gameObject.SetActive(true);
    }

    public void DesactiverPatience()
    {
        barrePatience.gameObject.SetActive(false);

    }
    public void AfficherDialogue(string texte)
    {
        bulleDialogue.SetActive(true);
        texteDialogue.text = texte;
    }
    public void CacherDialogue()
    {
        bulleDialogue.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
