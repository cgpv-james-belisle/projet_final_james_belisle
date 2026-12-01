using UnityEngine;

public class Monnaie : MonoBehaviour
{
    [SerializeField]
    private Piece donneesPiece;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public float GetValeurOr()
    {
        return donneesPiece.valeurOr;
    }

    public float GetValeurArgent()
    {
        return donneesPiece.valeurArgent;
    }
    public float GetValeurBronze()
    {
        return donneesPiece.valeurBronze;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
