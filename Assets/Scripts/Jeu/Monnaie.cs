using UnityEngine;
/// <summary>
/// Classe qui se réfère à une pièce.
/// </summary>
public class Monnaie : MonoBehaviour
{
    //Données du type de pièce
    [SerializeField]
    private Piece donneesPiece;

    /// <summary>
    /// Méthode qui permet d'accéder à la valeur en or de la pièce
    /// </summary>
    /// <returns>Un float représentant la valeur en or de la pièce</returns>
    public float GetValeurOr()
    {
        return donneesPiece.valeurOr;
    }
    /// <summary>
    /// Méthode qui permet d'accéder à la valeur en argent de la pièce
    /// </summary>
    /// <returns>Un float représentant la valeur en argent de la pièce</returns>
    public float GetValeurArgent()
    {
        return donneesPiece.valeurArgent;
    }
    /// <summary>
    /// Méthode qui permet d'accéder à la valeur en bronze de la pièce
    /// </summary>
    /// <returns>Un float représentant la valeur en bronze de la pièce</returns>
    public float GetValeurBronze()
    {
        return donneesPiece.valeurBronze;
    }
}
