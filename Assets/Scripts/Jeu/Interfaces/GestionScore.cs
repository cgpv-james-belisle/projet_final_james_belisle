using System;
using UnityEngine;

/// <summary>
/// Classe qui s'occupe de la section de l'interface liée au score
/// </summary>
public class GestionScore : MonoBehaviour
{
    [SerializeField]
    private GameObject[] etoilesScore;

    public int NbrEtoiles { get; private set; }

    [SerializeField]
    private TMPro.TextMeshProUGUI texteScore;


    //Section événements
    //Événement utilisable dans d'autres fonctions (ajout de fonctions à l'action)
    public delegate void PartiePerdue(bool victoire);
    public static event PartiePerdue partiePerdue;

    void Awake()
    {
        //Mettre le nombre d'étoiles avant que le contrôleur de jeu n'essaie de les avoir
        NbrEtoiles = etoilesScore.Length;
    }
    private void Start()
    {
        texteScore.text = $"Score : {ControleurJeu.Instance.Score}";
    }
    /// <summary>
    /// Méthode qui retire une étoile de l'interface lorsqu'un client insatisfait quitte le restaurant
    /// </summary>
    public void PerdreEtoile()
    {
        //À tester
        NbrEtoiles--;
        if (NbrEtoiles == 0)
        {
            partiePerdue?.Invoke(false);
        }
        etoilesScore[NbrEtoiles].SetActive(false);
    }
    /// <summary>
    /// Méthode qui permet d'indiquer visuellement le score au joueur lors de changements
    /// </summary>
    public void MettreAJourScore()
    {
        texteScore.text = $"Score: {ControleurJeu.Instance.Score}";
    }
}
