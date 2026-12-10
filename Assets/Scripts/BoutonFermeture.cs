using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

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
        Debug.Log("Fermeture?");
        fermetureUI?.Invoke();
        //Si l'interface toggle n'est pas nulle, on l'active. Sinon, rien.
        interfaceLiee.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
