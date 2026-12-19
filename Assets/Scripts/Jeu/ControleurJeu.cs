using System;
using UnityEngine;

public class ControleurJeu : MonoBehaviour
{
    //La partie qui permet d'en faire un singleton est grandement inspiré du contrôleur de jeu présenté à l'examen 1 du cours de Jeux 3D d'Alexandre Ouellet
    public static ControleurJeu Instance { get;private set; }

    public int Score {get; private set;}

    [SerializeField]
    private FileAttente gestionFile;

    [SerializeField]
    private SectionArgent afficheurMonnaie;

    [SerializeField]
    GestionScore gestionScore;

    private int etoilesScore;
    //Cette section contient le nombre de pièces déposées par le client.
    public int NbrOr { get; private set;}
    public int NbrArgent { get; private set;}
    public int NbrBronze { get; private set; }

    //Section événement pour les lumieres
    public static event Action<Color, float> onDifficulte;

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
        etoilesScore = gestionScore.NbrEtoiles;
        //Les événements délégués, selon cette vidéo: https://youtu.be/J01z1F-du-E?t=169&si=6tiADoVMe78efXFQ
        //Peuvent être utilisés par d'autres scripts sans besoin d'un singleton, s'il est static
        GestionScore.partiePerdue += PartiePerdue;

        //Section difficulte
        int difficulte = PlayerPrefs.GetInt("Difficulte");
        if (difficulte == 1) //Mode moyen
        {
            onDifficulte.Invoke(Color.violet, 8.0f);
        }
        else if (difficulte == 2) //Mode difficile
        {
            onDifficulte?.Invoke(Color.red, 10.0f);
        }
    }
    /// <summary>
    /// Méthode qui permet d'ajouter un client à la file d'attente sans avoir à utiliser le script de la file d'attente
    /// </summary>
    /// <param name="client">Le client qui sera ajouté à la file d'attente.</param>
    public void AssignerFile(Client client)
    {
        gestionFile.AjouterClientListe(client);
    } 
    /// <summary>
    /// Méthode qui s'occupe de mettre fin au jeu
    /// </summary>
    public void PauserJeu()
    {
        //Source pour la façon de pauser le jeu: https://discussions.unity.com/t/a-proper-way-to-pause-a-game/171102/5
        Time.timeScale = 0.0f;

    }
    /// <summary>
    /// Méthode qui permet au temps dans le jeu de s'écouler normalement
    /// </summary>
    public void ContinuerJeu()
    {
        Time.timeScale = 1.0f;
    }
    /// <summary>
    /// Méthode qui augmente une pièce au choix de un.
    /// </summary>
    /// <param name="typePiece">Version écrite du type de la pièce à incrémenter</param>
    public void IncrementerPiece(String typePiece)
    {
        if (typePiece =="PieceOr")
        {
            NbrOr++;
            Debug.Log("Or++");
        } else if (typePiece == "PieceArgent")
        {
            NbrArgent++;
            Debug.Log("Argent++");
        } else if (typePiece == "PieceBronze")
        {
            NbrBronze++;
            Debug.Log("Bronze++");
        } else
        {
            Debug.Log($"Type de pièce inconnu: {typePiece}");
        }
        afficheurMonnaie.MiseAJourMontant();
    }

    public void ReinitialiserPieces()
    {
        NbrArgent = 0;
        NbrBronze = 0;
        NbrOr = 0;
        afficheurMonnaie.MiseAJourMontant();
    }

    public void TransformerPieces(String typePieceAConvertir, String typePieceConvertie, int nbrPieceDepensees, int nbrPieceDonnees)
    {
        if (typePieceAConvertir == "Or")
        {
            NbrOr -= nbrPieceDepensees;
            if (typePieceConvertie == "Argent")
            {
                NbrArgent += nbrPieceDonnees;
            }
            else if (typePieceConvertie == "Bronze")
            {
                NbrBronze += nbrPieceDonnees;
            }
            else
            {
                Debug.Log($"Type de pièce convertie inconnu: {typePieceConvertie}");
            }
        }
        else if (typePieceAConvertir == "Argent")
        {
            NbrArgent -= nbrPieceDepensees;
            if (typePieceConvertie == "Or")
            {
                NbrOr += nbrPieceDonnees;
            }
            else if (typePieceConvertie == "Bronze")
            {
                NbrBronze += nbrPieceDonnees;
            }
            else
            {
                Debug.Log($"Type de pièce convertie inconnu: {typePieceConvertie}");
            }
        }
        else if (typePieceAConvertir == "Bronze")
        {
            NbrBronze -= nbrPieceDepensees;
            if (typePieceConvertie == "Or")
            {
                NbrOr += nbrPieceDonnees;
            }
            else if (typePieceConvertie == "Argent")
            {
                NbrArgent += nbrPieceDonnees;
            }
            else
            {
                Debug.Log($"Type de pièce convertie inconnu: {typePieceConvertie}");
            }
        }
        else
        {
            Debug.Log($"Type de pièce à convertir inconnu: {typePieceAConvertir}");
        }
        afficheurMonnaie.MiseAJourMontant();
    }

    public void ClientServi(float patienceRestante)
    {
        Score += Mathf.RoundToInt(patienceRestante);
    }
    /// <summary>
    /// Méthode qui réagit au départ d'un client non satisfait
    /// </summary>
    /// <param name="patiencePerdue">La patience du client au moment de son départ. Est égale au maximum si la patience était égale à 0.</param>
    public void ClientPerdu(float patiencePerdue)
    {
        Debug.Log("-1 etoile");
        Score -= Mathf.RoundToInt(patiencePerdue);
        gestionScore.PerdreEtoile();
        etoilesScore = gestionScore.NbrEtoiles;
    }
    public void PartiePerdue()
    {
        PauserJeu();
        if (Score > PlayerPrefs.GetInt("MeilleurScore"))
        {
            PlayerPrefs.SetInt("MeilleurScore", Score);
        }
    }

    public void AfficherOptions()
    {
        PauserJeu();
        
    }
    //On évite les fuites de mémoire en enlevent les fonctions des événements
    private void OnDestroy()
    {
        GestionScore.partiePerdue -= PartiePerdue;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
