using UnityEngine;

public class SectionStock : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Nourriture nourritureStock;

    [SerializeField]
    private TMPro.TextMeshProUGUI texteNourriture;
    void Start()
    {
        
    }

    public void ChangerNourriture(Nourriture plat)
    {
        nourritureStock = null;
        nourritureStock = plat;
        //Trouver le nom du plat et le mettre comme celui de la section stock.
        texteNourriture.text = nourritureStock.GetPlat().name;
    }

    public void InvoquerNourriture()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
