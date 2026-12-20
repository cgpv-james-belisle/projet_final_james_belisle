using System;
using UnityEngine;
/// <summary>
/// Classe qui contrôle la majorité du déroulement du jeu
/// </summary>
public class ControleurJeu : MonoBehaviour
{
    //La partie qui permet d'en faire un singleton est grandement inspiré du contrôleur de jeu présenté à l'examen 1 du cours de Jeux 3D d'Alexandre Ouellet
    public static ControleurJeu Instance { get;private set; }

    public int Score {get; private set;}

    #region Serializefield des gestionnaires liés
    [SerializeField]
    private FileAttente gestionFile;

    [SerializeField]
    private SectionArgent afficheurMonnaie;

    [SerializeField]
    private GestionScore gestionScore;

    [SerializeField]
    private GestionFinPartie gestionFinPartie;
    //Nécessaire pour s'assurer que toutes les interfaces susceptible de se superposer n'apparaîssent pas
    [SerializeField]
    private InterfaceJeu interfaceJeu;
    #endregion

    public int EtoilesScore { get; private set; }
    #region Compteurs d'argent
    //Cette section contient le nombre de pièces déposées par le client.
    public int NbrOr { get; private set;}
    public int NbrArgent { get; private set;}
    public int NbrBronze { get; private set; }
    #endregion

    //Nombre de clients choisis par le spawner
    public int NbrClients { get; private set; } 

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
        //Les événements délégués, selon cette vidéo: https://youtu.be/J01z1F-du-E?t=169&si=6tiADoVMe78efXFQ
        //Peuvent être utilisés par d'autres scripts sans besoin d'un singleton, s'il est static
        GestionScore.partiePerdue += PartieFinie;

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

    public void SetNbrClients(int nbrClients)
    {
        NbrClients = nbrClients;
        AfficherNbrClients(nbrClients);
    }

    public void AfficherNbrClients(int nbrClients)
    {
        interfaceJeu.MettreAJourNbrClients(nbrClients);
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
        } else if (typePiece == "PieceArgent")
        {
            NbrArgent++;
        } else if (typePiece == "PieceBronze")
        {
            NbrBronze++;
        } else
        {
            Debug.Log($"Type de pièce inconnu: {typePiece}");
        }
        afficheurMonnaie.MiseAJourMontant();
    }
    /// <summary>
    /// Méthode qui permet de réinitialiser le compteur de pièces et les pièces du système lorsqu'une transaction est complétée
    /// </summary>
    public void ReinitialiserPieces()
    {
        NbrArgent = 0;
        NbrBronze = 0;
        NbrOr = 0;
        afficheurMonnaie.MiseAJourMontant();
    }
    /// <summary>
    /// Méthode qui fait l'échange de pièces en utilisant les pièces du système
    /// Ne doit être lancée que lorsque Le nombre de pièces à convertir est suffisant.
    /// On ne peut convertir un type de pièces en lui-même.
    /// </summary>
    /// <param name="typePieceAConvertir">Nom de la monnaie qui sera convertie. Exemple: "Or", "Argent", "Bronze"</param>
    /// <param name="typePieceConvertie">Nom de la monnaie qui résultera de la conversion. Exemple: "Or", "Argent", "Bronze"</param>
    /// <param name="nbrPieceDepensees">Nombre de pièces nécessaires pour la conversion</param>
    /// <param name="nbrPieceDonnees">Nombre de pièces résultant de la conversion.</param>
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
    /// <summary>
    /// Méthode lancée lorsqu'un client est servi avec succès
    /// </summary>
    /// <param name="patienceRestante">Patience du client qui sera ajoutée au score</param>
    public void ClientServi(float patienceRestante)
    {
        Score += Mathf.RoundToInt(patienceRestante);
        gestionScore.MettreAJourScore();
    }
    /// <summary>
    /// Méthode qui réagit au départ d'un client non satisfait
    /// </summary>
    /// <param name="patiencePerdue">La patience du client au moment de son départ. Est égale au maximum si la patience était égale à 0.</param>
    public void ClientPerdu(float patiencePerdue)
    {
        Score -= Mathf.RoundToInt(patiencePerdue);
        EtoilesScore--;
        gestionScore.PerdreEtoile();
        gestionScore.MettreAJourScore();
        EtoilesScore = gestionScore.NbrEtoiles;
    }
    /// <summary>
    /// Méthode mettant fin au jeu
    /// </summary>
    /// <param name="victoire">Détermine si le jeu est gagné ou perdu.</param>
    public void PartieFinie(bool victoire)
    {
        EtoilesScore = gestionScore.NbrEtoiles;
        interfaceJeu.CacherTousInterfaces();
        ControleurJoueur.Instance.DeverouillerSouris();
        PauserJeu();
        if (Score > PlayerPrefs.GetInt("MeilleurScore"))
        {
            PlayerPrefs.SetInt("MeilleurScore", Score);
        }
        gestionFinPartie.AfficherEcranFin(victoire);
        
    }
    //On évite les fuites de mémoire en enlevent les fonctions des événements
    private void OnDestroy()
    {
        GestionScore.partiePerdue -= PartieFinie;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
