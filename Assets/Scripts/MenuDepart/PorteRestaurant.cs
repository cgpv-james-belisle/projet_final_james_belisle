using System.Collections;
using UnityEditor.Animations;
using UnityEngine;
[RequireComponent (typeof(Animator), typeof(AudioSource))]
public class PorteRestaurant : MonoBehaviour
{
    [SerializeField]
    private GameObject porte;

    [SerializeField]
    private AudioClip audioFermeture;
    [SerializeField]
    private AudioClip audioOuverture;

    private Animator animator;

    private AudioSource audioSource;

    private bool porteOuverte = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        //À noter que j'ai fait deux animateurs pour la porte selon la scène (la réaction avec la caméra n'était pas compatible avec la réaction de la porte face aux clients)
        animator = gameObject.GetComponent<Animator>();
        porteOuverte = false;
    }

    //private IEnumerator CoroutineAnimation(string nomAnimation)
    //{

    //    animator.Play(nomAnimation);
    //    yield return new WaitForEndOfFrame(); //60 frames puisque c'est la longueur de l'animation
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out CameraDepart camera) && !porteOuverte) //TODO: ajouter une réaction pour lorsque l'objet est un monstre client ou le joueur
        {
            animator.Play("OuvrirPorte");
            audioSource.clip = audioOuverture;
            audioSource.Play();
            //À la fin de l'animation, on laisse la porte à son angle de fin
            //porte.transform.Rotate(0, 150, 0);
            //Debug.Log("Script d'ouverture de porte déclenché");
            porteOuverte = true;
        }
        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Camera") && porteOuverte) //TODO: ajouter une réaction pour lorsque l'objet est un monstre client ou le joueur
        {
            audioSource.clip = audioFermeture;
            audioSource.Play();
            animator.Play("FermerPorte");
            //À la fin de l'animation, on laisse la porte à son angle de fin
            //porte.transform.Rotate(Vector3.zero);
            //Debug.Log("Script de fermeture");
            porteOuverte = false;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
