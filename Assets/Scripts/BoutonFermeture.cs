using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
/// <summary>
/// Variante du script FermetureMenu, puisque je n'ai pas trouvé comment rendre un paramètre nullable sans causer d'erreurs
/// </summary>
public class BoutonFermeture : MonoBehaviour
{

    [SerializeField, Tooltip("Interface liée au bouton")]
    private GameObject interfaceLiee;

    public static Action fermetureUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    /// <summary>
    /// Méthode simple pour fermer l'interface liée au bouton de fermeture
    /// </summary>
    public void SurClic()
    {
        fermetureUI?.Invoke();
        interfaceLiee.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
