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
        InterfaceCommande.fermerUI += FermerInterfaceCommande;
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
    /// Méthode qui permet de fermer l'interface de commande
    /// Lancée par l'événement provenant de InterfaceCommande lorsque le gameobject se désactive
    /// </summary>
    private void FermerInterfaceCommande()
    {
        affiche = false;
    }
    private void OnDestroy()
    {
        InterfaceCommande.fermerUI -= FermerInterfaceCommande;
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
            AfficherInterfaceCommande();
        }
    }
}
