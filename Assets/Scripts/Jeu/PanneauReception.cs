using UnityEngine;
/// <summary>
/// Script adapté au panneau de réception provenant originalement du coffre de paiement
/// </summary>
public class PanneauReception : MonoBehaviour
{

    [SerializeField]
    private Vector3 tailleBoiteCast = new Vector3(3f, 3f, 3f);

    [SerializeField]
    private float distanceDetection = 2.0f;

    [SerializeField]
    private GameObject interfaceReception;

    private int layerJoueur;

    private QueryTriggerInteraction interaction;


    private bool affiche;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interfaceReception.SetActive(false);
        //Source pour simplifier la sélection de layers: https://docs.unity3d.com/2020.1/Documentation/ScriptReference/LayerMask.GetMask.html
        layerJoueur = LayerMask.GetMask("Joueur");
    }
    /// <summary>
    /// Méthode qui affiche l'interface de réception
    /// </summary>
    private void AfficherInterfaceReception()
    {
        if (!affiche)
        {
            interfaceReception.SetActive(true);
            affiche = true;
        }
        
    }
    /// <summary>
    /// Méthode qui cache l'interface de réception
    /// </summary>
    private void CacherInterfaceReception()
    {
        interfaceReception.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //Le layer du joueur est trouvé dans Start()
        if (Physics.BoxCast(transform.position,
             tailleBoiteCast / 2,
             transform.forward,
             out RaycastHit frappe,
             transform.rotation,
             distanceDetection, layerJoueur, interaction))
        {
            if (!affiche)
                AfficherInterfaceReception();
        }
        else
        {
            if (affiche)
            {
                CacherInterfaceReception();
                affiche = false;
            }
        }
    }
}
