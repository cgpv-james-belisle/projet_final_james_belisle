using System.Diagnostics.CodeAnalysis;
using UnityEngine;
/// <summary>
/// Classe qui permet de réagir à l'interaction de conversion du joueur.
/// </summary>
public class BoutonConversion : MonoBehaviour
{

    [SerializeField, NotNull]
    private Piece pieceAConvertir;

    [SerializeField, NotNull]
    private Piece pieceConvertie;

    private string typePieceAConvertir;
    private string typePieceConvertie;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pieceAConvertir == pieceConvertie)
        {
            Debug.LogError($"{gameObject.name}: Une conversion ne peut pas se faire entre des pièces du même type.");
        }
        ObtenirTypePieces();
    }
    /// <summary>
    /// Méthode qui permet de s'assurer que les valeurs des pièces sont valides.
    /// </summary>
    private void ObtenirTypePieces()
    {
        //C'est hard-codé parce que je ne crois pas que j'ajouterai des type de pièces
        if (pieceAConvertir.valeurBronze == 1)
        {
            typePieceAConvertir = "Bronze";
        } else if (pieceAConvertir.valeurArgent == 1)
        {
            typePieceAConvertir = "Argent";
        } else if (pieceAConvertir.valeurOr == 1)
        {
            typePieceAConvertir = "Or";
        }
        else
        {
            Debug.Log($"{gameObject.name}: Type de pièce non détecté: {pieceAConvertir.name}");
            return;
        }

        if (pieceConvertie.valeurBronze == 1)
        {
            typePieceConvertie = "Bronze";
        }
        else if (pieceConvertie.valeurArgent == 1)
        {
            typePieceConvertie = "Argent";
        }
        else if (pieceConvertie.valeurOr == 1)
        {
            typePieceConvertie = "Or";
        } else
        {
            Debug.Log($"Type de pièce à convertir inconnu: {pieceConvertie.name}");
        }

        if (typePieceAConvertir == typePieceConvertie)
        {
            Debug.LogError($"Même pièces utilisées dans le script de {gameObject.name}");
        }
    }
    /// <summary>
    /// Fonction qui sert à convertir la monnaie choisie vers l'autre
    /// </summary>
    public void Convertir()
    {
        Debug.Log("Convertir appele");
        //Vérifier si on convertir en descendant
        if (pieceAConvertir.valeurOr > pieceConvertie.valeurOr)
        {
            DescendrePieces();
        }
        //Sinon on convertir en montant de type
        else
        {
            AmeliorerPieces();
        }
    }
    /// <summary>
    /// Méthode qui permet d'échanger une pièce vers le type supérieur
    /// </summary>
    private void AmeliorerPieces()
    {
        ControleurJeu controleurJeu = ControleurJeu.Instance;
        int nbPourConversion = 0;
        //Puisqu'on augmente le rang des pièces, le résultat sera évidement de 1.
        int nbConverti = 1;
        if (typePieceAConvertir == "Argent")
        {
            nbPourConversion = Mathf.RoundToInt(pieceConvertie.valeurOr / pieceAConvertir.valeurOr);
            if (controleurJeu.NbrArgent >= nbPourConversion)
            {
                controleurJeu.TransformerPieces("Argent", "Or", nbPourConversion, nbConverti);
                SpawnPieces.Instance.Transaction(pieceAConvertir, pieceConvertie, nbPourConversion, nbConverti);
            }
        } else
        { //Donc, la pièce à convertir est du bronze;
            if (typePieceConvertie == "Argent")
            {
                nbPourConversion = Mathf.RoundToInt(pieceConvertie.valeurArgent / pieceAConvertir.valeurArgent);
                if (controleurJeu.NbrBronze >= nbPourConversion)
                {
                    controleurJeu.TransformerPieces("Bronze", "Argent", nbPourConversion, nbConverti);
                    SpawnPieces.Instance.Transaction(pieceAConvertir, pieceConvertie, nbPourConversion, nbConverti);
                }
            } else
            {
                nbPourConversion = Mathf.RoundToInt(pieceConvertie.valeurOr/pieceAConvertir.valeurOr);
                if (controleurJeu.NbrBronze >= nbPourConversion)
                {
                    controleurJeu.TransformerPieces("Bronze", "Or", nbPourConversion, nbConverti);
                    SpawnPieces.Instance.Transaction(pieceAConvertir, pieceConvertie, nbPourConversion, nbConverti);
                }
            }

        }
    }
    /// <summary>
    /// Méthode qui permet d'échanger une pièce contre le type inférieur
    /// </summary>
    private void DescendrePieces()
    {
        ControleurJeu controleurJeu = ControleurJeu.Instance;
        //Puisqu'on descent de rang la pièce, il ne faudra qu'une pièce à convertir.
        int nbPourConversion = 1;
        int nbConverti = 0;
        if (typePieceAConvertir == "Or")
        {
            if (typePieceConvertie == "Argent")
            {
                //par exemple, Or.valeur argent = 2, Argent.valeurArgent = 1.   2 * 1 = 2 pièces d'argent au résultat
                nbPourConversion = 1;
                nbConverti = Mathf.RoundToInt(pieceConvertie.valeurArgent * pieceAConvertir.valeurArgent);

                if (controleurJeu.NbrOr >= nbPourConversion)
                {
                    controleurJeu.TransformerPieces("Or", "Argent", nbPourConversion, nbConverti);
                    SpawnPieces.Instance.Transaction(pieceAConvertir, pieceConvertie, nbPourConversion, nbConverti);
                }
            }
            else
            { //Pour le bronze:
                nbPourConversion = 1; //1/0.25 = 4 pièces de bronze
                nbConverti = Mathf.RoundToInt(pieceConvertie.valeurBronze * pieceAConvertir.valeurBronze);

                if (controleurJeu.NbrOr >= nbPourConversion)
                {
                    controleurJeu.TransformerPieces("Or", "Bronze", nbPourConversion, nbConverti);
                    SpawnPieces.Instance.Transaction(pieceAConvertir, pieceConvertie, nbPourConversion, nbConverti);
                }
            }
        } else //Sinon, si c'est une pièce d'argent:
        {
            nbPourConversion = 1;
            nbConverti = Mathf.RoundToInt(pieceConvertie.valeurBronze * pieceAConvertir.valeurBronze);

            if (controleurJeu.NbrArgent >= nbPourConversion)
            {
                controleurJeu.TransformerPieces("Argent", "Bronze", nbPourConversion, nbConverti);
                SpawnPieces.Instance.Transaction(pieceAConvertir, pieceConvertie, nbPourConversion, nbConverti);
            }
        }
        
    }
 
    // Update is called once per frame
    void Update()
    {
        
    }
}
