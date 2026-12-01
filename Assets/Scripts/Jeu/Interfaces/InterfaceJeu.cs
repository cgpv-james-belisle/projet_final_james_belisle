using UnityEngine;

public class InterfaceJeu : MonoBehaviour
{
    [SerializeField]
    private GameObject interfaceFinJeu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interfaceFinJeu.SetActive(false);
        GestionScore.ActionAucuneEtoile += FinirJeu;
    }
    private void FinirJeu()
    {
        //Pauser le jeu
        Time.timeScale = 0.0f;
        interfaceFinJeu.SetActive(true);

    }

    private void OnDestroy()
    {
        GestionScore.ActionAucuneEtoile -= FinirJeu;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
