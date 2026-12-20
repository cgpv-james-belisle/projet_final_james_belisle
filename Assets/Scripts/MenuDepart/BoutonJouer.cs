using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// Classe de base désignant le bouton "Jouer" du menu de départ
/// </summary>

public class BoutonJouer : MonoBehaviour
{

    /// <summary>
    /// Méthode qui se lance lorsque le joueur appuie sur le bouton, dirige vers la scène du jeu principal
    /// </summary>
    public void Appuye()
    {
        SceneManager.LoadScene("JeuPrincipal");
    }
}
