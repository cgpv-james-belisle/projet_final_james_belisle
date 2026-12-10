using System;
using UnityEngine;

public class GestionScore : MonoBehaviour
{
    [SerializeField]
    private GameObject[] etoilesScore;

    private int nbrEtoiles;

    [SerializeField]
    private TMPro.TextMeshProUGUI texteScore;


    //Section événements
    //Événement utilisable dans d'autres fonctions (ajout de fonctions à l'action)
    public delegate void PartiePerdue();
    public static event PartiePerdue partiePerdue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nbrEtoiles = etoilesScore.Length;
        texteScore.text = $"Score : {ControleurJeu.Instance.Score}";
    }

    public void PerdreEtoile()
    {
        //À tester
        nbrEtoiles--;
        if (nbrEtoiles == 0)
        {
            partiePerdue?.Invoke();
        }
        etoilesScore[nbrEtoiles].SetActive(false);
        
    }
    public void MettreAJourScore()
    {
        texteScore.text = $"Score: {ControleurJeu.Instance.Score}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
