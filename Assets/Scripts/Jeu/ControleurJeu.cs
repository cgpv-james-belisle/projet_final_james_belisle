using UnityEngine;

public class ControleurJeu : MonoBehaviour
{
    //La partie qui permet d'en faire un singleton est grandement inspiré du contrôleur de jeu présenté à l'examen 1 du cours de Jeux 3D d'Alexandre Ouellet
    public static ControleurJeu Instance { get;private set; }

    public int Score {get; private set;}

    [SerializeField]
    private FileAttente gestionFile;
    
    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        Score = 0;
        //Les événements délégués, selon cette vidéo: https://youtu.be/J01z1F-du-E?t=169&si=6tiADoVMe78efXFQ
        //Peuvent être utilisés par d'autres scripts sans besoin d'un singleton, s'il est static
        GestionScore.ActionAucuneEtoile += PartiePerdue;
    }

    public void AssignerFile(Client client)
    {
        gestionFile.AjouterClientListe(client);
    } 
    public void FinirJeu()
    {
        //Source pour la façon de pauser le jeu: https://discussions.unity.com/t/a-proper-way-to-pause-a-game/171102/5
        Time.timeScale = 0.0f;

    }

    public void ClientServi(float patienceRestante)
    {
        Score += Mathf.RoundToInt(patienceRestante);
    }

    public void ClientPerdu(float patiencePerdue)
    {
        Score -= Mathf.RoundToInt(patiencePerdue);
        //TODO: ajouter un appel à l'interface pour perdre une étoile.
    }
    public void PartiePerdue()
    {

    }
    //On évite les fuites de mémoire en enlevent les fonctions des événements
    private void OnDestroy()
    {
        GestionScore.ActionAucuneEtoile -= PartiePerdue;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
