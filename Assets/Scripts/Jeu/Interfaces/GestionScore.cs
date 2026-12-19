using System;
using UnityEngine;

public class GestionScore : MonoBehaviour
{
    [SerializeField]
    private GameObject[] etoilesScore;

    public int NbrEtoiles { get; private set; }

    [SerializeField]
    private TMPro.TextMeshProUGUI texteScore;


    //Section événements
    //Événement utilisable dans d'autres fonctions (ajout de fonctions à l'action)
    public delegate void PartiePerdue();
    public static event PartiePerdue partiePerdue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NbrEtoiles = etoilesScore.Length;
        texteScore.text = $"Score : {ControleurJeu.Instance.Score}";
    }

    public void PerdreEtoile()
    {
        Debug.Log($"Étoiles: {NbrEtoiles} - 1");
        //À tester
        NbrEtoiles--;
        if (NbrEtoiles == 0)
        {
            partiePerdue?.Invoke();
        }
        etoilesScore[NbrEtoiles].SetActive(false);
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
