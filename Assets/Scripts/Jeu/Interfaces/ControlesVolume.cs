using System;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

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

    private float valeurVolumeBase;

    [SerializeField]
    private float valeurMinSlider = 0f;

    [SerializeField]
    private float valeurMaxSlider = 1f;

    [SerializeField]
    AudioMixer audioMixer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        valeurVolumeBase = (valeurMaxSlider + valeurMinSlider) / 2;
        sliderEffets.value = valeurVolumeBase;
        sliderMusique.value = valeurVolumeBase;
        //Mettre le volume au milieux
        audioMixer.SetFloat("VolumeMusique", (maxVolumeDecibel + minVolumeDecibel) / 2);
        audioMixer.SetFloat("VolumeEffets", (maxVolumeDecibel + minVolumeDecibel) / 2);

        //Restreindre les valeurs du slider
        sliderEffets.minValue = valeurMinSlider;
        sliderEffets.maxValue = valeurMaxSlider;
        sliderEffets.value = valeurVolumeBase;


        sliderMusique.minValue = valeurMinSlider;
        sliderMusique.maxValue = valeurMaxSlider;
        //Modifier la musique pour que tout marche
        ModificationSliderMusique(valeurVolumeBase);
        ModificationSliderEffets(valeurVolumeBase);
        sliderMusique.value = valeurVolumeBase;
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
