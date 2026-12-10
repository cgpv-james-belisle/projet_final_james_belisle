using UnityEngine;

public class Lanterne : MonoBehaviour
{
    private Light lumiere;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //S'abonner à l'événement approprié
        lumiere = GetComponentInChildren<Light>();
        ControleurJeu.onDifficulte += ChangerEclairage;
    }

    /// <summary>
    /// Méthode qui change l'éclairage de la lanterne
    /// </summary>
    /// <param name="couleur">La couleur émise par la lanterne</param>
    /// <param name="intensite">L'intensité de l'éclairage de la lanterne</param>
    public void ChangerEclairage(Color couleur, float intensite)
    {
        lumiere.color = couleur;
        lumiere.intensity = intensite;
    }
    /// <summary>
    /// Fonction qui se lance dès que le gameobject est détruit
    /// </summary>
    private void OnDestroy()
    {
        //Désabonnement
        ControleurJeu.onDifficulte -= ChangerEclairage;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
