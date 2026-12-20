using UnityEngine;
/// <summary>
/// Classe gérant le bouton qui fait apparaître le menu options sur l'écran de départ
/// </summary>
public class BoutonOptions : MonoBehaviour
{

    [SerializeField]
    private GameObject menuBoutons;

    [SerializeField]
    private GameObject menuOptions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuOptions.SetActive(false);
    }
    /// <summary>
    /// Méthode lancée au clic sur le bouton qui fait apparaître l'interface d'options.
    /// </summary>
    public void ClicBouton()
    {
        menuOptions.SetActive(true);
        menuBoutons.SetActive(false);
    }
}
