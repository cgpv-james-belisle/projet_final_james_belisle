using System;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// Classe qui gère l'Apparence de l'interface de fin de jeu
/// </summary>

public class InterfaceFinJeu : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI texteVerdict;

    [SerializeField]
    private GameObject[] etoiles;

    [SerializeField]
    private TMPro.TextMeshProUGUI texteScore;

    [SerializeField]
    private TMPro.TextMeshProUGUI meilleurScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    /// <summary>
    /// Méthode qui se lance dès que l'interface apparaôt
    /// </summary>
    private void OnEnable()
    {
        //S'assurer qu'on puisse contrôler notre souris
        ControleurJoueur.Instance.DeverouillerSouris();
        ControleurJeu.Instance.PauserJeu();
    }
    /// <summary>
    /// Méthode qui initialise les données de l'interface de fin de jeu
    /// </summary>
    /// <param name="gagnePerdu">Détermine l'apparence du titre de l'interface(true = victoire, false = défaite)</param>
    public void AfficherScore(bool gagnePerdu)
    {
        if (gagnePerdu)
        {
            texteVerdict.text = "Victoire!";
            texteVerdict.color = Color.lawnGreen;
        } else
        {
            texteVerdict.text = "Défaite";
            texteVerdict.color = Color.red;
        }
        meilleurScore.text = $"Meilleur score: {PlayerPrefs.GetInt("MeilleurScore")}";
        texteScore.text = $"Score: {ControleurJeu.Instance.Score}";
        AfficherEtoiles();

    }
    /// <summary>
    /// Méthode qui affiche les étoiles de l'interface selon le score
    /// </summary>
    public void AfficherEtoiles()
    {
        for (int i = 0; i < ControleurJeu.Instance.EtoilesScore; i++) {
            etoiles[i].SetActive(true);
            if (!etoiles[i].activeSelf)
                Debug.Log("Pas active");
        }
    }
    /// <summary>
    /// Méthode qui permet au joueur de revenir à l'écran de départ.
    /// </summary>
    public void QuitterJeu()
    {
        SceneManager.LoadScene("MenuDepart");
    }
    /// <summary>
    /// Méthode qui permet au joueur de recommencer le jeu sur la même difficulté
    /// </summary>
    public void Recommencer()
    {
        SceneManager.LoadScene("JeuPrincipal");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
