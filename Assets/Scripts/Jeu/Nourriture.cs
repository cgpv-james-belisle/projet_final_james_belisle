using UnityEngine;

public class Nourriture : MonoBehaviour
{
    [SerializeField]
    private Plat infosPlat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    /// <summary>
    /// Méthode qui vérifie si le plat peut être acheté
    /// </summary>
    /// <param name="piecesOr">Nombre de pièces d'or collectées</param>
    /// <param name="piecesArgent">Nombre de pièces d'argent collectées</param>
    /// <param name="piecesBronze">Nombre de pièces de bronze collectées</param>
    /// <returns>Vrai si la nourriture peut être achetée, faux si la nourriture ne peut pas être achetée</returns>
    public bool Achetable(int piecesOr, int piecesArgent, int piecesBronze)
    {
        if (piecesOr >= infosPlat.prixOr &&
            piecesArgent >= infosPlat.prixArgent &&
            piecesBronze >= infosPlat.prixBronze)
        {
            return true;
        }
        return false;
    }
    /// <summary>
    /// Méthode qui rend accessible les prix du plat
    /// </summary>
    /// <returns>Un tableau contenant, en ordre, le prix en pièces d'or, en pièces d'argent et en pièces de bronze</returns>
    public int[] getPrix()
    {
        int[] prix = new int[3] { infosPlat.prixOr, infosPlat.prixArgent, infosPlat.prixBronze };
        return prix;
    }

    public Plat GetPlat()
    {
        return infosPlat;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
