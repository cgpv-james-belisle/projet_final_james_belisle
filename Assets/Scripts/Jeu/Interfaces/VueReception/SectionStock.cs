using System;
using UnityEngine;
/// <summary>
/// Classe gérant une des sections stockant de la nourriture achetée sur l'interface de réception
/// </summary>
public class SectionStock : MonoBehaviour
{

    public Plat NourritureStock { get; private set; }
    private InterfaceReception parent;

    [SerializeField]
    private TMPro.TextMeshProUGUI texteNourriture;

    public static event Action<Plat> onInvoquer;
    void Start()
    {
        //Dans la hierarchie, on a fondSection, et ensuite SectionReception, donc deux couches de parenté.
        parent = transform.parent.transform.parent.GetComponentInParent<InterfaceReception>();
    }
    /// <summary>
    /// Méthode qui est lancée par l'interface de réception lorsqu'un plat est acheté
    /// </summary>
    /// <param name="plat">Le type de plat à assigner à la section</param>
    public void ChangerNourriture(Plat plat)
    {
        NourritureStock = null;
        NourritureStock = plat;
        //Trouver le nom du plat et le mettre comme celui de la section stock.
        texteNourriture.text = NourritureStock.name;
    }
    /// <summary>
    /// Méthode qui se lance au clic sur le bouton assigné à la section de stockage.
    /// Elle relaye l'ordre à son parent qui contient les gameObjects liés aux plats.
    /// </summary>
    public void InvoquerNourriture()
    {
        if (NourritureStock != null)
        {
            //On fait apparaître la nourriture, puis 
            parent.InvoquerNourriture(NourritureStock);
            onInvoquer?.Invoke(NourritureStock);
            NourritureStock = null;
            texteNourriture.text = "Aucun plat ici.";
        }
    }
}
