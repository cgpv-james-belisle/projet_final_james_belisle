using System;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
/// <summary>
/// Classe gérant la section volume des options
/// </summary>
public class ControlesVolume : MonoBehaviour
{
    [SerializeField]
    private Slider sliderMusique;

    [SerializeField]
    private Slider sliderEffets;
    [SerializeField]
    private TMPro.TextMeshProUGUI texteMusique;
    [SerializeField]
    private TMPro.TextMeshProUGUI texteEffets;

    

    [SerializeField]
    private float minVolumeDecibel = -80.0f;

    [SerializeField]
    private float maxVolumeDecibel = 20.0f;


    [SerializeField]
    private float valeurMinSlider = 0f;

    [SerializeField]
    private float valeurMaxSlider = 1f;

    [SerializeField]
    AudioMixer audioMixer;

    private float valeurBaseMusique;
    private float valeurBaseEffets;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Restreindre les valeurs des sliders
        sliderEffets.minValue = valeurMinSlider;
        sliderEffets.maxValue = valeurMaxSlider;


        sliderMusique.minValue = valeurMinSlider;
        sliderMusique.maxValue = valeurMaxSlider;

        //Pour éviter les problèmes  où ouvrir l'interface augmente le son
        audioMixer.GetFloat("VolumeEffets", out valeurBaseEffets);
        audioMixer.GetFloat("VolumeMusique", out valeurBaseMusique);
        sliderMusique.value = valeurBaseMusique;
        sliderEffets.value = valeurBaseEffets;
    }

    public void ModificationSliderMusique(float valeur)
    {
        float valeurConvertie = ConvertirLineaireVersExponentiel(valeur);
        PlayerPrefs.SetFloat("VolumeMusique", valeurConvertie);
        audioMixer.SetFloat("VolumeMusique", valeurConvertie);
        texteMusique.text = $"{valeurConvertie.ToString("F2")}";
    }

    public void ModificationSliderEffets(float valeur)
    {
        float valeurConvertie = ConvertirLineaireVersExponentiel(valeur);
        PlayerPrefs.SetFloat("VolumeEffets", valeurConvertie);
        audioMixer.SetFloat("VolumeEffets", valeurConvertie);
        audioMixer.SetFloat("Volume", valeurConvertie);
        //Source pour restreindre le nombre après la virgule: https://discussions.unity.com/t/print-to-only-two-decimal-places/32729
        texteEffets.text = $"{valeurConvertie.ToString("F2")}";
    }

    /// <summary>
    /// Convertit le pourcentage linéaire du bouton vers le bon niveau de décibels afin que l'effet du contrôle
    /// corresponde au volume entendu.
    /// 
    /// MÉTHODE EMPRUNTÉE AUX NOTES DE COURS D'ALEXANDRE OUELLET (https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/?h=musique#gerer-lintensite-sonore)
    /// </summary>
    /// <param name="volumeLineaire">Le pourcentage de puissance sonore à affecter.</param>
    /// <returns>Le nombre de décibels qui correspond à cet effet.</returns>
    private float ConvertirLineaireVersExponentiel(float volumeLineaire)
    {
        float minDb = minVolumeDecibel / 10.0f - 12.0f;
        float maxDb = maxVolumeDecibel / 10.0f - 12.0f;
        float etenduDb = maxDb - minDb;
        float echelleExponentielle = Mathf.Lerp(1.0f, Mathf.Pow(3.321928f, etenduDb), volumeLineaire);
        float pourcentageLog = Mathf.Log(echelleExponentielle, 3.321928f) / etenduDb;
        float volumeDB = Mathf.Lerp(minVolumeDecibel, maxVolumeDecibel, pourcentageLog);

        return volumeDB;
    }

    private void OnDisable()
    {
        //S'assurer que si le joueur utilise le bouton X, le jeu puisse être jouable quand-même
        if (SceneManager.GetActiveScene().name == "JeuPrincipal") //Le problème fait surface durant le jeu principal, pas pendant le menu.
        {
            ControleurJoueur.Instance.VerouillerSouris();
            ControleurJeu.Instance.ContinuerJeu();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
