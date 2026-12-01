using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "Plat", menuName = "Scriptable Objects/Plat")]
public class Plat : ScriptableObject
{
    public string nom;
    public string[] synonymes;

    public int prixOr;
    public int prixArgent;
    public int prixBronze;
}
