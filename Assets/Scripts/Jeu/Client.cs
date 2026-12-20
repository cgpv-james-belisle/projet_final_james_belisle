using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Classe gérant le comportement du client
/// </summary>
public class Client : MonoBehaviour
{
    #region Composants et variables d'état

    public Animator AnimateurModele{get;private set;}
    public NavMeshAgent Agent{ get; private set; }
    #endregion

    #region accesseurs et variables serialized
    /// <summary>
    /// ScriptableObject contenant le plat que le client commandera
    /// </summary>
    public Plat platChoisi { get; private set; }

    [SerializeField, Tooltip("Le canva du client qui contient la bulle de dialogue et la barre de patience")]
    private InterfaceClient UIClient;

    /// <summary>
    /// Patience maximale (-1 patience par seconde) du client.
    /// </summary>
    [field:SerializeField]
    public int PatienceMax { get; private set; }
    public int PatienceActuelle { get; private set; }

    [SerializeField]
    private string[] formulesCommande;
    #endregion
    #region machine à états et variables modifiées dans le code
    private string appelationPlat;
    private bool commandeFaite;
    private string texteCommande;

    //Code d'état client fortement inspiré des notes de cours d'Alexandre Ouellet: https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/#lier-la-machine-a-la-boucle-de-jeu
    private EtatClient etatPrecedent;
    private EtatClient etatSuivant;
    #endregion

    //Source pour l'utilisation d'une variable pour arrêter ma coroutine:
    Coroutine coroutinePatience;

    public static event Action onClientParti;

    private void Start()
    {
        AnimateurModele.SetInteger("Patience", PatienceMax);
        PatienceMax -= PlayerPrefs.GetInt("Difficulte") * 5; //Difficulte 1: -5 patience, 2: -10 patience. Le mode facile ne réduit pas la patience maximale.
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Agent = transform.GetComponent<NavMeshAgent>();
        if (Agent == null)
            Debug.Log("Agent pas trouvé");
        Agent.updatePosition = true;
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

        etatPrecedent = null;
        //Puisque l'agent se fait assigner une position dans la file, il commence en déplacement.
        etatSuivant = new EtatDeplacement();
        commandeFaite = false;
    }
    /// <summary>
    /// Classe assignant le plat choisi par le client.
    /// </summary>
    /// <param name="plat">Type de plat choisi par le client.</param>
    public void ChoisirCommande(Plat plat)
    {
        platChoisi = plat;
        PreparerTexteCommande();
    }
    /// <summary>
    /// Méthode qui gère le format du texte de la commande du client
    /// </summary>
    private void PreparerTexteCommande()
    {
        int indexDifficulte = PlayerPrefs.GetInt("Difficulte");
        if (UnityEngine.Random.Range(0, 3) <= indexDifficulte) //IndexDifficulte va de 0 à 2.
        {//Difficulte 0: 100% nom réel, Difficulte 1: 0, 1 comparé à 0,1,2 (66%), Difficulte 2: 0,1,2 (100% synonyme)
            appelationPlat = platChoisi.synonymes[0].ToLower();
        } else
        {
            appelationPlat = platChoisi.nom.ToLower();
        }
        texteCommande = $"{formulesCommande[UnityEngine.Random.Range(0,2)]} {appelationPlat}";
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
            ControleurJeu.Instance.ClientPerdu(PatienceMax);
            
            //S'il s'impatiente alors qu'il est en mode commande, alors on s'assure qu'il fasse avancer la file derriere lui
            if (FileAttente.Instance.GetPremierClientCommande() == this)
            {
                ControleurJeu.Instance.ReinitialiserPieces();
            }
        }
        StopCoroutine(coroutinePatience);
        DesactiverUI();
        StartCoroutine(CoroutineDespawn());
    }
    /// <summary>
    /// Coroutine simple qui permet au client de disparaître après cinq secondes, une fois qu'il quitte le restaurant
    /// </summary>
    /// <returns>Une attente de 5 secondes avant de despawn</returns>
    private IEnumerator CoroutineDespawn()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }
    /// <summary>
    /// Méthode qui permet d'accéder au type de plat choisi par le client
    /// </summary>
    /// <returns></returns>
    public Plat GetPlatChoisi()
    {
        return platChoisi;
    }
    /// <summary>
    /// Méthode qui permet d'afficher la barre de patience du client et de la drainer
    /// </summary>
    private void ActiverPatience()
    {
        PatienceActuelle = PatienceMax;
        UIClient.ActiverPatience(PatienceMax);
        coroutinePatience = StartCoroutine(CoroutineDrainPatience());
    }
    /// <summary>
    /// Méthode qui fait disparaître l'interface du client
    /// </summary>
    private void DesactiverUI()
    {
        UIClient.CacherDialogue();
        UIClient.DesactiverPatience();
    }
    /// <summary>
    /// Coroutine un peu plus complexe qui sert à réduire la patience et faire réagir l'animator ainsi que la barre de patience.
    /// </summary>
    /// <returns>Ruen du tout</returns>
    private IEnumerator CoroutineDrainPatience()
    {
        while (PatienceActuelle >0)
        {
            PatienceActuelle--;
            UIClient.MettreAJourBarre(PatienceActuelle);
            yield return new WaitForSeconds(1.0f);
            //Permet de mettre à jour l'animation d'attente au besoin
            AnimateurModele.SetInteger("Patience", PatienceActuelle);
        }
        //Une fois que la patience est à zéro, on le fait quitter
        etatSuivant = new EtatQuitter();
        if (FileAttente.Instance.GetPremierClientCommande() == this)
        {
            FileAttente.Instance.ClientCommandeFaite(false);
        }
        else
        { //Puisque la file gère déjà la perte du score, alors on s'assure que le score descent pareil si on perd un client par patience.
            ControleurJeu.Instance.ClientPerdu(PatienceMax);
        }

    }
    /// <summary>
    /// Méthode qui réagit lorsqu'un client est en position de commande dans la file
    /// </summary>
    public void Commander()
    {
        ActiverPatience();
        UIClient.AfficherDialogue(texteCommande);
        SpawnPieces.Instance.CalculerPieces(platChoisi);
    }
    /// <summary>
    /// Méthode permettant d'accéder à la destination du client
    /// </summary>
    /// <returns>Les coordonées de la destination du client</returns>
    public Vector3 GetDestination()
    {
        return Agent.destination;
    }
    /// <summary>
    /// Méthode qui permet d'assigner une destination au client
    /// </summary>
    /// <param name="positionDeplacement">Les coordonées de la destination choisie pour le client</param>
    public void ChangerDestination(Vector3 positionDeplacement)
    {
        bool reussi = Agent.SetDestination(positionDeplacement);
        if (!reussi)
        {
            //Si ça marche pas, on attends une seconde avant de lui redemander
            StartCoroutine(CoroutineDelaiChangementDestination(positionDeplacement));
        }
    }
    /// <summary>
    /// Coroutine très basique qui ne sert qu'à contourner un bug avec le navmesh.
    /// </summary>
    /// <param name="destination">Destination que l'on souhaite assigner à l'agent</param>
    /// <returns>Attente de une seconde</returns>
    private IEnumerator CoroutineDelaiChangementDestination(Vector3 destination)
    {
        bool reussi = false;
        //On essaie de set la destination jusqu'à ce que ça marche
        while (!reussi)
        {
            Debug.Log("Test du cooldown de spawn");
            if (!Agent.isActiveAndEnabled)
            {
                Debug.Log("Agent pas actif");
            }
            //Si l'agent n'est pas considéré sur une surface, on le mets sur une surface
            if (
                NavMesh.SamplePosition(
                transform.position,
                out NavMeshHit emplacementNavMesh,
                10f, //Distance maximale 
                NavMesh.AllAreas)
                ) {
                Debug.Log("Problème avec la position sur la surface");
                transform.position = emplacementNavMesh.position;
            }

            yield return new WaitForSeconds(0.5f);
            //Si ça marche pas, on attends une seconde avant de lui redemander
            Agent.SetDestination(destination);
        }
        yield return new WaitForSeconds(1.0f);
        Agent.SetDestination(destination);
    }
    /// <summary>
    /// Méthode qui se lance à partir du spawner de nourriture et qui fait réagir le client selon le plat donné.
    /// </summary>
    /// <param name="platRecu">Le plat donné au client.</param>
    public void ReceptionCommande(Plat platRecu)
    {
        if (platRecu == platChoisi)
        {
            FileAttente.Instance.ClientReceptionFaite(true);
        } else
        {
            FileAttente.Instance.ClientReceptionFaite(false);
        }
        StopCoroutine(coroutinePatience);
    }
    /// <summary>
    /// Fonction qui détermine quand le client peut commencer sa commande
    /// </summary>
    private void VerifierQuandCommander()
    {
        if (!Agent.hasPath || Agent.pathPending) //S'assurer que ce script ne se lance pas au début de partie
            return;

        //On peut vérifier si ce client se trouve à la position de commande ainsi
        if (FileAttente.Instance.GetPremierClientCommande() == this)
        {
            //Si le client est presque ou déjà rendu au lieu de commande
            if (Agent.remainingDistance <= 0.5f)
            {
                //Alors on commande
                Commander();
                //Et on s'assure de ne pas relancer cette fonction.
                commandeFaite = true;
            }
        }
    }
    /// <summary>
    /// Méthode qui permet au client de comparer la nourriture commandée avec la nourriture choisie
    /// </summary>
    /// <param name="plat">Le type de plat reçu</param>
    public void RecevoirPlat(Plat plat)
    {
        if (plat == platChoisi) {
            //Rendre le jeu un peu plus réaliste (client "mange rapidement" le plat
            StartCoroutine(DelaiReception());
        } else
        {
            etatSuivant = new EtatQuitter();
            QuitterRestaurant(false);
        }
        
    }
    /// <summary>
    /// Coroutine faisant attendre le client deux secondes à la réception une fois son plat reçu
    /// Sert à simuler la digestion du client
    /// </summary>
    /// <returns>Attente de 2 secondes</returns>
    private IEnumerator DelaiReception()
    {
        yield return new WaitForSeconds(2);
        QuitterRestaurant(true);
    }


    private void OnDestroy()
    {
        onClientParti?.Invoke();
    }
    // Update is called once per frame
    void Update()
    {
        if (Agent.isPathStale)
        {
            Debug.Log("Bloqué");
        }
        //S'assurer de pas lancer la fonction si la commande est déjà faite
        if (!commandeFaite)
            VerifierQuandCommander();
        //Section de code empruntée aux notes de cours d'Alexandre Ouellet sur les machine à état (https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/#lier-la-machine-a-la-boucle-de-jeu)
        if (etatPrecedent != etatSuivant)
        {
            etatSuivant.OnEntrer(this);
        }
        // On n'a plus besoin de cette valeur, on fait donc la mise à jour
        etatPrecedent = etatSuivant;
        etatSuivant = etatSuivant.OnExecuter(this);      // Met à jour le prochain état à exécuter. 
                                                            // À partir de ce point, l'état de la frame est accessible dans etatPrecedent (voir ligne au-dessus).

        if (etatPrecedent != etatSuivant)
        {
            etatPrecedent.OnSortir(this);
        }
    }
}
