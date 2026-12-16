using UnityEngine;

public class PanneauReception : MonoBehaviour
{

    [SerializeField]
    private Vector3 tailleBoiteCast = new Vector3(3f, 3f, 3f);

    [SerializeField]
    private float distanceDetection = 2.0f;

    [SerializeField]
    private GameObject interfaceReception;

    private int layerJoueur;

    private QueryTriggerInteraction interaction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interfaceReception.SetActive(false);
        //Source pour simplifier la sélection de layers: https://docs.unity3d.com/2020.1/Documentation/ScriptReference/LayerMask.GetMask.html
        layerJoueur = LayerMask.GetMask("Joueur");
    }

    private void AfficherInterfaceReception()
    {
        interfaceReception.SetActive(true);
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
            AfficherInterfaceReception();
        }
    }
}
