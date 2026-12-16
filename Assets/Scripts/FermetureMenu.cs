using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class FermetureMenu : MonoBehaviour
{

    [SerializeField, Tooltip("Interface liée au bouton")]
    private GameObject interfaceLiee;

    [SerializeField, Tooltip("Interface à ouvrir au besoin")]
    private GameObject interfaceToggle;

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
        //Si l'interface toggle est nulle, alors on peut continuer le jeu.
        if (interfaceToggle == null)
        {
            ControleurJeu.Instance.ContinuerJeu();
        }
        interfaceToggle?.SetActive(true);
        interfaceLiee.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
