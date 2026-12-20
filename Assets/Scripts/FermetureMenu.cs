using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
/// <summary>
/// Classe qui s'associe à un bouton qui ferme une interface pour en ouvrir une autre.
/// </summary>
public class FermetureMenu : MonoBehaviour
{

    [SerializeField, Tooltip("Interface liée au bouton")]
    private GameObject interfaceLiee;

    [SerializeField, Tooltip("Interface à ouvrir au besoin")]
    private GameObject interfaceToggle;

    public static Action fermetureUI;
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
}
