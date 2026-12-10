using UnityEngine;

public class DonneesReception : MonoBehaviour
{
    private Nourriture[] stockNourriture;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stockNourriture = new Nourriture[3];
    }

    public bool AjouterRepas(Nourriture repas)
    {
        for (int i = 0; i < stockNourriture.Length; i++)
        {
            if (stockNourriture[i] == null)
            {
                stockNourriture[i] = repas;
                return true;
            }
        }
        return false;
    }

    public Nourriture[] tabNourriture()
    {
        return stockNourriture;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
