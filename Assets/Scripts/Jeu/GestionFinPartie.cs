using UnityEngine;

/// <summary>
/// Classe servant à gérer l'interface de fin de jeu pour lorsqu'il faut qu'elle apparaisse.
/// </summary>
public class GestionFinPartie : MonoBehaviour
{

    [SerializeField]
    private InterfaceFinJeu interfaceFinJeu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    /// <summary>
    /// Méthode qui initialise l'interface de fin de jeu
    /// </summary>
    /// <param name="gagne">Détermine le message affiché par l'Interface de fin de jeu</param>
    public void AfficherEcranFin(bool gagne)
    {
        interfaceFinJeu.gameObject.SetActive(true);
        interfaceFinJeu.AfficherScore(gagne);
    }
}
