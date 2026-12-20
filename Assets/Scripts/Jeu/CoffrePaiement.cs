using UnityEngine;
/// <summary>
/// Classe du coffre qui s'occupe de faire appraître le menu de paiement
/// </summary>
public class CoffrePaiement : MonoBehaviour
{
    [SerializeField]
    private Vector3 tailleBoiteCast = new Vector3(10f, 10f, 10f);

    [SerializeField]
    private float distanceDetection = 10.0f;

    [SerializeField]
    private InterfaceJeu interfaceJeu;

    private int layerJoueur;

    private bool affiche;

    private QueryTriggerInteraction interaction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        //Source pour simplifier la sélection de layers: https://docs.unity3d.com/2020.1/Documentation/ScriptReference/LayerMask.GetMask.html
        layerJoueur = LayerMask.GetMask("Joueur");
        affiche = false;
    }
    /// <summary>
    /// Méthode qui permet d'afficher l'interface de commande
    /// </summary>
    private void AfficherInterfaceCommande()
    {
        //Éviter de lancer plusieurs fois l'instruction
        if (!affiche)
        {
            interfaceJeu.AfficherCommande();
            affiche = true;
        }
    }
    /// <summary>
    /// Méthode qui cache l'interface de commande
    /// </summary>
    private void CacherInterfaceCommande()
    {
        interfaceJeu.CacherCommande();
    }

    void Update()
    {
        //Le layer du joueur est trouvé dans Start(). Source pour le boxcasting: https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/physics/boxcast
        if (Physics.BoxCast(transform.position,
            tailleBoiteCast / 2,
            transform.forward,
            out RaycastHit frappe,
            transform.rotation,
            distanceDetection, layerJoueur, interaction))
        {
            if (!affiche)
                AfficherInterfaceCommande();
        } else  {
            if (affiche)
            {
                CacherInterfaceCommande();
                affiche = false;
            }
        }
       
    }
}
