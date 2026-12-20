using NUnit.Framework;
using UnityEngine;
/// <summary>
/// Scriptable object qui décrit un plat
/// </summary>
[CreateAssetMenu(fileName = "Plat", menuName = "Scriptable Objects/Plat")]
public class Plat : ScriptableObject
{
    public string nom;
    public string[] synonymes;

    public int prixOr;
    public int prixArgent;
    public int prixBronze;
}
