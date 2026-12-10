using UnityEngine;

public class BoutonOptions : MonoBehaviour
{

    [SerializeField]
    private GameObject menuBoutons;

    [SerializeField]
    private GameObject menuOptions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuOptions.SetActive(false);
    }
    public void ClicBouton()
    {
        menuOptions.SetActive(true);
        menuBoutons.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
