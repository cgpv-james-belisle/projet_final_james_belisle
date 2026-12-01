using System;
using UnityEngine;

public class GestionScore : MonoBehaviour
{
    [SerializeField]
    private GameObject[] etoilesScore;

    private int nbrEtoiles;


    //Section événements
    //Événement utilisable dans d'autres fonctions (ajout de fonctions à l'action)
    public delegate void PartiePerdue();
    public static event PartiePerdue ActionAucuneEtoile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nbrEtoiles = etoilesScore.Length;
    }

    private void PerdreEtoile()
    {
        //À tester
        nbrEtoiles--;
        if (nbrEtoiles == 0)
        {
            ActionAucuneEtoile?.Invoke();
        }
        etoilesScore[nbrEtoiles].SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
