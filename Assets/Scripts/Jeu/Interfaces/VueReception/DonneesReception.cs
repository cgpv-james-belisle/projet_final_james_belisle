using UnityEngine;

public class DonneesReception : MonoBehaviour
{
    private Nourriture[] stockNourriture;

    private InterfaceReception enfant;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        stockNourriture = new Nourriture[3];
        enfant = GetComponentInChildren<InterfaceReception>();
        SectionStock.onInvoquer += SupprimerRepas;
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
    /// <summary>
    /// Méthode lancée lorsqu'on invoque un plat
    /// </summary>
    /// <param name="plat">Le type de plat invoqué</param>
    public void SupprimerRepas(Plat plat)
    {
        for (int i = 0; i < stockNourriture.Length; i++) {
            if (stockNourriture[i] != null && stockNourriture[i].GetPlat() == plat)
            {
                stockNourriture[i] = null;
                return;
            }
        }
        Debug.Log("Nourriture à supprimer non trouvée?");
    }
    /// <summary>
    /// Méthode qui se lance à la destruction de l'objet
    /// </summary>
    private void OnDestroy()
    {
        //Éviter les pertes de mémoire
        SectionStock.onInvoquer -= SupprimerRepas;
    }
    /// <summary>
    /// Méthode qui rend accessible le tableau stockant les nourriture à l'interface de réception
    /// </summary>
    /// <returns>Le tableau de stockage des repas commandés</returns>
    public Nourriture[] GetTabNourriture()
    {
        return stockNourriture;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
