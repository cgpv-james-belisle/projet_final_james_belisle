using TMPro;
using UnityEngine;

public class InterfaceFinJeu : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI texteVerdict;

    [SerializeField]
    private GameObject[] etoiles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void AfficherScore(bool gagnePerdu, int nbrEtoiles)
    {
        //Afficher le texte
        if (gagnePerdu)
        {
            texteVerdict.text = "Victoire!";
            texteVerdict.color = Color.lawnGreen;
        } else
        {
            texteVerdict.text = "Défaite";
            texteVerdict.color = Color.red;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
