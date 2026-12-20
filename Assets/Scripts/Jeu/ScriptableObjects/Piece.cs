using UnityEngine;

/// <summary>
/// Classe désignant le scriptable object d'une pièce
/// </summary>
[CreateAssetMenu(fileName = "Piece", menuName = "Scriptable Objects/Piece")]
public class Piece : ScriptableObject
{
    public float valeurOr;
    public float valeurArgent;
    public float valeurBronze;
}
