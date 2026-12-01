using UnityEngine;
using UnityEngine.AI;

[RequireComponent (typeof(NavMeshAgent), typeof(Rigidbody))]
public class Client : MonoBehaviour
{
    #region Composants et variables d'état
    private NavMeshAgent agent;
    private bool place = false;

    public Animator AnimateurModele{get;private set;}
    public NavMeshAgent Agent{ get; private set; }
    #endregion

    #region accesseurs et variables serialized
    public Rigidbody RigidBody {  get; private set; }
    /// <summary>
    /// ScriptableObject contenant le plat que le client commandera
    /// </summary>
    public Plat platChoisi { get; private set; }

    [SerializeField, Tooltip("Le canva du client qui contient la bulle de dialogue et la barre de patience")]
    private GameObject UIClient;

    /// <summary>
    /// Patience maximale (-1 patience par seconde) du client.
    /// </summary>
    [SerializeField]
    private float patienceMax;
    
    [SerializeField]
    private string[] formulesCommande;
    #endregion
    #region machine à états et variables modifiées dans le code
    private string appelationPlat;
    public float PatienceActuelle {get;private set;}
    private bool commandeChoisie;
    private string texteCommande;

    //Code d'état client fortement inspiré des notes de cours d'Alexandre Ouellet: https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/#lier-la-machine-a-la-boucle-de-jeu
    private EtatClient etatPrecedent;
    private EtatClient etatSuivant;
    #endregion



    private void Start()
    {
        RigidBody = GetComponent<Rigidbody>();
        Agent = GetComponent<NavMeshAgent>();
        AnimateurModele.SetInteger("Patience", 20);
        etatPrecedent = null;
        //Puisque l'agent se fait assigner une position dans la file, il commence en déplacement.
        etatSuivant = new EtatDeplacement();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        //Deuxième vérification
        if (!agent.isOnNavMesh)
        {
            //Section de code suggéré par ChatGPT pour solutionner le problème de navmesh agent qui ne détecte pas le plancher.
            //Provient d'une conversation avec chatGPT du 23 Novembre 2026
            NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit hit,
            5f,
            agent.areaMask
            );

            agent.Warp(hit.position);
        }
        commandeChoisie = false;
        //Puisque le modèle a besoin d'avoir l'animateur, on obtient l'animateur de l'enfant
        if (transform.Find("Monster09") != null) //Monster09 est le nom du modèle que je vais animer.
        {
            //Source pour le .Find() : https://stackoverflow.com/questions/25763587/how-can-i-find-child-gameobject
            AnimateurModele = transform.Find("Monster09").GetComponent<Animator>();
        }
        else
        {
            Debug.LogError($"L'enfant de {gameObject.name} doit avoir un animateur.");
        }
    }
    public void ChoisirCommande(Plat plat)
    {
        platChoisi = plat;
        commandeChoisie = true;
        PreparerTexteCommande();
    }
    private void PreparerTexteCommande()
    {
        int indexDifficulte = PlayerPrefs.GetInt("Difficulte");
        if (Random.Range(0, 10) > indexDifficulte)
        {
            appelationPlat = platChoisi.synonymes[0].ToLower();
        } else
        {
            appelationPlat = platChoisi.nom.ToLower();
        }
        texteCommande = $"{formulesCommande[0]} {appelationPlat}";
        Debug.Log(texteCommande);
    }
    /// <summary>
    /// Méthode qui permet au client de se diriger vers la sortie du restaurant
    /// </summary>
    /// <param name="commandeSatisfaite">Détermine si le joueur perds des points ou gagne des points</param>
    public void QuitterRestaurant(bool commandeSatisfaite)
    {
        etatSuivant = new EtatQuitter();
        if (commandeSatisfaite)
        {
            ControleurJeu.Instance.ClientServi(PatienceActuelle);
        } else
        {
            ControleurJeu.Instance.ClientPerdu(patienceMax);
        }

    }
    private void ActiverPatience()
    {
        PatienceActuelle = patienceMax;

    }
    private void Commander()
    {

    }
    public Vector3 GetDestination()
    {
        return agent.destination;
    }
    public void ChangerDestination(Vector3 positionDeplacement)
    {
        agent.SetDestination(positionDeplacement);
    }

    public void ReceptionCommande(Plat platRecu)
    {
        if (platRecu == platChoisi)
        {

        } else
        {
            QuitterRestaurant(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (agent.isPathStale)
        {
            Debug.Log("Bloqué");
        }

        //Section de code empruntée aux notes de cours d'Alexandre Ouellet sur les machine à état (https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/#lier-la-machine-a-la-boucle-de-jeu)
        if (etatPrecedent != etatSuivant)
        {
            etatSuivant.OnEntrer(this);
        }
        // On n'a plus besoin de cette valeur, on fait donc la mise à jour
        etatPrecedent = etatSuivant;
        etatSuivant =   etatSuivant.OnExecuter(this);      // Met à jour le prochain état à exécuter. 
                                                            // À partir de ce point, l'état de la frame est accessible dans etatPrecedent (voir ligne au-dessus).

        if (etatPrecedent != etatSuivant)
        {
            etatPrecedent.OnSortir(this);
        }
    }
}
