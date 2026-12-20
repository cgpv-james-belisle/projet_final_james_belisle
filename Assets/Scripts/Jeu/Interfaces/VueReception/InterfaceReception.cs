using UnityEngine;

public class InterfaceReception : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private SectionStock[] stockage = new SectionStock[3];

    [SerializeField]
    private Nourriture[] objetsPlats;

    [SerializeField]
    private SpawnNourriture spawnNourriture;

    private DonneesReception parent;

    private void Awake()
    {
        parent = GetComponentInParent<DonneesReception>();
    }
    void Start()
    {
        
    }
    private void OnEnable()
    {
        ControleurJoueur.Instance.DeverouillerSouris();
        //Obtenir les données du parent et les assigner
        for (int i = 0; i < stockage.Length; i++)
        {
            //Si les données contiennent un plat, alors on l'ajoute à nos sections de stock.
            if (parent.GetTabNourriture()[i] != null)
            {
                stockage[i].ChangerNourriture(parent.GetTabNourriture()[i].GetPlat());
            }
        }
    }
    private void OnDisable()
    {
        ControleurJoueur.Instance.VerouillerSouris();
    }
    /// <summary>
    /// Méthode qui se lance lorsque DonneesReception (le parent) a un nouveau plat ajouté.
    /// </summary>
    /// <param name="plat"></param>
    public bool PlatAjoute(Plat plat)
    {
        for (int i=0;i<stockage.Length;i++)
        {
            //Vérifier si un espace est ligne, sinon rien ne se passe et on a gaspillé de l'argent.
            if (stockage[i].NourritureStock == null)
            {
                stockage[i].ChangerNourriture(plat);
                return true;
            }
        }
        return false;
    }
    /// <summary>
    /// Méthode qui permet d'invoquer une nourriture en stock
    /// </summary>
    /// <param name="platChoisi">Le type de nourriture à invoquer</param>
    public void InvoquerNourriture(Plat platChoisi)
    {
        Nourriture nourritureAInvoquer = new Nourriture();
        //Vérifier si on l'a en stock avant de le faire apparaître
        for (int i=0;i<objetsPlats.Length;i++)
        {
            //Choisir le bon plat
            if (objetsPlats[i].GetPlat() == platChoisi)
            {
                nourritureAInvoquer = objetsPlats[i];
                spawnNourriture.ApparaitrePlat(nourritureAInvoquer);
                FileAttente.Instance.GetPremierClientReception().RecevoirPlat(nourritureAInvoquer.GetPlat());
                return;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
