using TMPro;
using UnityEngine;

public class InterfaceClient : MonoBehaviour
{
    [SerializeField]
    private GameObject bulleDialogue;
    [SerializeField, Tooltip("Le textmesh pro du dialogue")] 
    private TextMeshProUGUI texteDialogue;
    [SerializeField]
    private GameObject barrePatience;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barrePatience.gameObject.SetActive(false);
    }

    public void ActiverPatience(float patienceMax)
    {
        barrePatience.gameObject.SetActive(true);

        
    }
    public void AfficherDialogue(string texte)
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
