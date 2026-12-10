using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BarrePatience : MonoBehaviour
{
    private float patienceMax;

    private InterfaceClient interfaceClient;

    [SerializeField]
    private Image devantBarre;

    [SerializeField]
    private Client parent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Il faut avoir le parent du parent pour connaître le client.
        InterfaceClient interfaceParent = GetComponentInParent<InterfaceClient>();
        patienceMax = parent.PatienceMax;
    }
    /// <summary>
    /// Méthode qui remplis la barre de patience selon la valeur choisie
    /// </summary>
    /// <param name="patienceActuelle"></param>
    public void MettreAJourPatience(int patienceActuelle)
    {
        devantBarre.fillAmount = patienceActuelle/patienceMax;
    }
    /// <summary>
    /// Méthode qui se lance dès qu'on active la barre de patience
    /// </summary>
    private void OnEnable()
    {
        
        //Remplir la barre au complet juste au cas où
        devantBarre.fillAmount = patienceMax / patienceMax;
    }
    // Update is called once per frame
    void Update()
    {

    }
}
