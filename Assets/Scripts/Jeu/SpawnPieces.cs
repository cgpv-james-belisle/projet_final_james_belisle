using UnityEngine;

public class SpawnPieces : MonoBehaviour
{
    [SerializeField]
    private Monnaie PieceOr;
    [SerializeField]
    private Monnaie PieceArgent;
    [SerializeField]
    private Monnaie PieceBronze;

    private bool convertir;

    private AudioSource audioSource;

    //Oui le singleton est nécessaire puisque lier les clients au spawner de pièces va être dérangeant
    public static SpawnPieces Instance{ get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource= GetComponent<AudioSource>();
    }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        } else
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /// <summary>
    /// Méthode qui calcule les pièces à déposer pour pouvoir payer
    /// </summary>
    /// <param name="platChoisi">Le plat que le client a choisi</param>
    public void CalculerPieces(Plat platChoisi)
    {
        //Une chance sur deux de forcer le joueur à convertir
        convertir = Random.Range(0, 2) == 1? true : false;
        //Le choix de la monnaie avec laquelle on s'attend que le joueur paye.
        int choixMonnaiePaiement = Random.Range(0, 3);
        if (!convertir)
        {
            Debug.Log("Aucune conversion");
            if (choixMonnaiePaiement == 0) //Or:
            {
                for (int i = 0; i < platChoisi.prixOr; i++) {
                    SpawnPiece(PieceOr);
                    ControleurJeu.Instance.IncrementerPiece("PieceOr");
                }
            } else if (choixMonnaiePaiement == 1)
            {
                for (int i = 0; i < platChoisi.prixArgent; i++)
                {
                    SpawnPiece(PieceArgent);
                    ControleurJeu.Instance.IncrementerPiece("PieceArgent");
                }
            } else
            {
                for (int i=0; i< platChoisi.prixBronze;i++)
                {
                    SpawnPiece(PieceBronze);
                    ControleurJeu.Instance.IncrementerPiece("PieceBronze");
                }
            }
        } else
        { //Taux d'échange: Or-->Argent: 1: 2 Or-->Bronze: 1:4 Argent: Bronze: 1:2 Bronze-->Argent: 2:1 Bronze-->Or 4:1 Argent-->Or: 2:1
            //Puisque choixPiece = 0 réfère à l'or, 1 réfère à l'argent et 2 réfère au bronze, alors on a juste besoin d'un tableau contenant nos variables.
            Monnaie[] tabPieces = { PieceOr, PieceArgent, PieceBronze };
            //Une des deux monnaies: Argent(0), Bronze(1)
            int choixMonnaieConversion = Random.Range(0, 3);
            //Si les deux sont pareils, on réinitialise la monnaie à convertir jusqu'à ce qu'ils soient différents
            while (choixMonnaiePaiement == choixMonnaieConversion)
            {
                choixMonnaieConversion = Random.Range(0, 3);
            }
            Debug.Log($"Conversion de {tabPieces[choixMonnaieConversion]} vers: {tabPieces[choixMonnaiePaiement]}");
            //On converti pour savoir combien de pièces on doit spawn
            int nbrPieces = Conversion(choixMonnaiePaiement, choixMonnaieConversion, platChoisi);
            //On spawn la pièce qu'on va devoir convertir
            for (int i = 0; i < nbrPieces; i++)
            {
                SpawnPiece(tabPieces[choixMonnaieConversion]);
                ControleurJeu.Instance.IncrementerPiece($"{tabPieces[choixMonnaieConversion].name}");
            }
        }
    }
    /// <summary>
    /// Méthode qui assure l'apparition de pièces suffisantes pour convertir au prix
    /// </summary>
    /// <param name="choixMonnaiePaiement">Pièce qui sera utilisée pour le paiement.</param>
    /// <param name="choixMonnaieConversion">Pièce qui devra être convertie pour le paiement</param>
    /// <param name="platChoisi">Plat que le client va commander.</param>
    /// <returns>Le nombre de pièces qu'il faut pour faire la conversion appropriée</returns>
    private int Conversion(int choixMonnaiePaiement, int choixMonnaieConversion, Plat platChoisi)
    { //0 = Or, 1 = Argent, 2 = Bronze;
        Monnaie[] tabPieces = { PieceOr, PieceArgent, PieceBronze };
        int nbPiecesPaiement = 0;
        if (tabPieces[choixMonnaiePaiement].GetValeurOr() > tabPieces[choixMonnaieConversion].GetValeurOr()) //Si on convertir vers le haut (Or<--Argent<--Bronze)
        { //Source de CeilToInt(), nécessaire pour s'assurer que j'ai une pièce en extra au pire et non une pièce de moins: https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Mathf.CeilToInt.html
            if (choixMonnaiePaiement == 0) //Si on paie par or.
            { //Donc le calcul en exemple: 1 / 0.25 * 2 (2 = prix en or du plat, 1 = valeur or de la pièce or, 0.25 = valeur or de la pièce choisie)
                nbPiecesPaiement = Mathf.CeilToInt(tabPieces[choixMonnaiePaiement].GetValeurOr() / tabPieces[choixMonnaieConversion].GetValeurOr()) * platChoisi.prixOr;
            }
            else //Si on paie par argent
            {
                nbPiecesPaiement = Mathf.CeilToInt(tabPieces[choixMonnaiePaiement].GetValeurArgent() / tabPieces[choixMonnaieConversion].GetValeurArgent()) * platChoisi.prixOr;
            }
        } else //Si on convertir vers le bas (Or-->Argent-->Bronze)
        {
            if (choixMonnaiePaiement == 1) //Si on paie par argent
            {
                nbPiecesPaiement = Mathf.CeilToInt(platChoisi.prixArgent / tabPieces[choixMonnaieConversion].GetValeurArgent());
            }
            else //Si on paie par bronze
            {

                //Prix exemple: 4 bronze
                //Monnaie convertie: argent (2 bronzes)

                //4 bronzr / 2 argent = 2 pièces d'argent nécessaires

                //Prix exemple: 8 bronze
                //Monnaie convertie: or (4 bronze)

                //8 bronze / 4 bronze = 2 pièces d'or nécessaires
                nbPiecesPaiement = Mathf.CeilToInt(platChoisi.prixBronze / tabPieces[choixMonnaieConversion].GetValeurBronze());
            }
        }
        return nbPiecesPaiement;
    }
    /// <summary>
    /// Méthode qui fait apparaître la pièce choisie
    /// </summary>
    /// <param name="pieceChoisie">Le script de la pièce choisie</param>
    private void SpawnPiece(Monnaie pieceChoisie)
    {
        Quaternion anglesRandom = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));
        Instantiate(pieceChoisie,
            transform.position,
            anglesRandom, this.transform);
        audioSource.Play();
    }
    /// <summary>
    /// Méthode qui fait disparaître les pièces des clients une fois l'achat effectué.
    /// </summary>
    public void AchatFini()
    {
        //Source pour cette méthode pour supprimer toutes les pièces une fois la transaction faite: https://discussions.unity.com/t/destroy-all-children-of-object/92016
        foreach (Transform pieceEnfant in this.transform)
        {
            Destroy(pieceEnfant.gameObject);
        }
    }

    public void Transaction(Piece typePieceAConvertir, Piece typePieceConvertie, int nbrMonnaieConvertir, int nbrMonnaieConvertie)
    {
        foreach (Transform pieceEnfant in transform)
        {
            Monnaie monnaie = pieceEnfant.GetComponent<Monnaie>();
            if (monnaie.GetValeurOr() == typePieceAConvertir.valeurOr)
            {
                Destroy(pieceEnfant.gameObject);
                nbrMonnaieConvertir--;
                //Si on a supprimé le nombre requis de pièces pour la conversion, on sort du foreach
                if (nbrMonnaieConvertir == 0)
                {
                    break;
                }
            }
        }
        
        //Trouver quel gameobject faire spawn
        Monnaie pieceConvertie;
        if (PieceOr.GetValeurOr() == typePieceConvertie.valeurOr)
        {
            pieceConvertie = PieceOr;
        }
        else if (PieceArgent.GetValeurOr() == typePieceConvertie.valeurOr)
        {
            pieceConvertie = PieceArgent;
        }
        else
        {
            pieceConvertie = PieceBronze;
        }
        //Faire apparaitre la piece le nombre de fois necessaires
        for (int i = 0; i < nbrMonnaieConvertie; i++)
        {
            SpawnPiece(pieceConvertie);
        }
    }
}
